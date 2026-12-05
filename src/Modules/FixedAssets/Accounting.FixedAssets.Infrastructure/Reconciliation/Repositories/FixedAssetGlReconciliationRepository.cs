
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.FixedAssets.Application.Reconciliation.DTOs;
using Accounting.FixedAssets.Application.Reconciliation.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.FixedAssets.Domain.Reconciliation.Entities;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Persistence.Reconciliation.Repositories;

public sealed class FixedAssetGlReconciliationRepository
    : IFixedAssetGlReconciliationRepository
{
    private const string AssetCostType = "Asset Cost";
    private const string AccumulatedDepreciationType = "Accumulated Depreciation";

    private readonly AppDbContext _context;

    public FixedAssetGlReconciliationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetGlReconciliationResponse> GetReconciliationAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetGlReconciliationQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var book = await _context.Set<AccountingBook>()
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == accountingBookId,
                cancellationToken);

        if (book is null)
            throw new InvalidOperationException(
                "Accounting book was not found.");

        // Historical categories are included even if currently inactive.
        var categoriesQuery = _context.Set<FixedAssetCategory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.AccountingBookId == accountingBookId);

        if (query.CategoryId.HasValue)
        {
            categoriesQuery = categoriesQuery.Where(
                x => x.Id == query.CategoryId.Value);
        }

        var categories = await categoriesQuery.ToListAsync(
            cancellationToken);

        if (query.CategoryId.HasValue && categories.Count == 0)
            throw new InvalidOperationException(
                "The selected fixed asset category was not found in this accounting book.");

        var categoryLookup = categories.ToDictionary(x => x.Id);

        var accountTypes = new Dictionary<Guid, string>();

        foreach (var category in categories)
        {
            RegisterAccount(
                accountTypes,
                category.AssetAccountId,
                AssetCostType);

            RegisterAccount(
                accountTypes,
                category.AccumulatedDepreciationAccountId,
                AccumulatedDepreciationType);
        }

        var accountIds = accountTypes.Keys.ToHashSet();

        var categoryAccountBalances = accountIds.ToDictionary(
            id => id,
            _ => 0m);

        // Load all historical snapshots effective on or before the requested date.
        var historyQuery = _context.Set<FixedAssetBalanceHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.AccountingBookId == accountingBookId
                && x.EffectiveDate <= query.AsOfDate);

        if (query.CategoryId.HasValue)
        {
            historyQuery = historyQuery.Where(
                x => x.CategoryId == query.CategoryId.Value);
        }

        var historyRecords = await historyQuery
            .OrderBy(x => x.FixedAssetId)
            .ThenByDescending(x => x.EffectiveDate)
            .ThenByDescending(x => x.RecordedAtUtc)
            .ToListAsync(cancellationToken);

        // Detect assets that have no historical snapshots yet.
        // This prevents silently presenting incomplete historical balances.
        var currentAssetsQuery = _context.Set<FixedAsset>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.AccountingBookId == accountingBookId
                && x.AcquisitionDate <= query.AsOfDate);

        if (query.CategoryId.HasValue)
        {
            currentAssetsQuery = currentAssetsQuery.Where(
                x => x.CategoryId == query.CategoryId.Value);
        }

        var currentAssetIds = await currentAssetsQuery
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var historicalAssetIds = historyRecords
            .Select(x => x.FixedAssetId)
            .ToHashSet();

        var missingHistoryAssetIds = currentAssetIds
            .Where(id => !historicalAssetIds.Contains(id))
            .ToList();

        if (missingHistoryAssetIds.Count > 0)
        {
            throw new InvalidOperationException(
                $"{missingHistoryAssetIds.Count} fixed asset(s) have no balance history. " +
                "Historical reconciliation requires opening balance snapshots or a history backfill.");
        }

        // Select exactly one latest snapshot per asset.
        var latestSnapshots = historyRecords
            .GroupBy(x => x.FixedAssetId)
            .Select(group => group
                .OrderByDescending(x => x.EffectiveDate)
                .ThenByDescending(x => x.RecordedAtUtc)
                .First())
            .ToList();

        foreach (var snapshot in latestSnapshots)
        {
            // TransferOut and Disposal remove the asset from this book.
            if (string.Equals(
                    snapshot.MovementType,
                    "TransferOut",
                    StringComparison.OrdinalIgnoreCase)
                || string.Equals(
                    snapshot.MovementType,
                    "Disposal",
                    StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!categoryLookup.TryGetValue(
                    snapshot.CategoryId,
                    out var category))
            {
                throw new InvalidOperationException(
                    $"Historical category {snapshot.CategoryId} was not found.");
            }

            if (!string.Equals(
                    snapshot.CurrencyCode,
                    book.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Fixed asset {snapshot.FixedAssetId} uses currency " +
                    $"{snapshot.CurrencyCode}, which differs from accounting " +
                    $"book currency {book.CurrencyCode}.");
            }

            // Impairment and revaluation are posted directly to the asset account.
            var adjustedAssetCost =
                snapshot.AcquisitionCost
                - snapshot.AccumulatedImpairment
                + snapshot.RevaluationAdjustment;

            if (adjustedAssetCost < 0)
                throw new InvalidOperationException(
                    $"Fixed asset {snapshot.FixedAssetId} has a negative adjusted asset cost.");

            categoryAccountBalances[category.AssetAccountId] +=
                adjustedAssetCost;

            categoryAccountBalances[
                category.AccumulatedDepreciationAccountId] +=
                snapshot.AccumulatedDepreciation;
        }

        var accounts = await _context.Set<Account>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId
                && accountIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        var accountLookup = accounts.ToDictionary(x => x.Id);

        var journals = await _context.Set<JournalEntry>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.AccountingBookId == accountingBookId
                && x.JournalDate <= query.AsOfDate
                && (x.Status == JournalStatus.Posted
                    || x.Status == JournalStatus.Reversed))
            .ToListAsync(cancellationToken);

        var glBalances = accountIds.ToDictionary(
            id => id,
            _ => 0m);

        foreach (var journal in journals)
        {
            foreach (var line in journal.Lines)
            {
                if (!accountIds.Contains(line.AccountId))
                    continue;

                var currencyCode = line.Debit.Amount > 0
                    ? line.Debit.CurrencyCode
                    : line.Credit.CurrencyCode;

                if (!string.Equals(
                        currencyCode,
                        book.CurrencyCode,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"Journal {journal.JournalNumber} contains a currency " +
                        $"different from accounting book currency {book.CurrencyCode}.");
                }

                var debit = line.Debit.Amount;
                var credit = line.Credit.Amount;

                var isAccumulatedDepreciation =
                    accountTypes[line.AccountId] ==
                    AccumulatedDepreciationType;

                var movement = isAccumulatedDepreciation
                    ? credit - debit
                    : debit - credit;

                glBalances[line.AccountId] += movement;
            }
        }

        var lines = new List<FixedAssetGlReconciliationLineResponse>();

        foreach (var accountId in accountIds.OrderBy(x => x))
        {
            if (!accountLookup.TryGetValue(accountId, out var account))
            {
                throw new InvalidOperationException(
                    $"Mapped fixed asset account {accountId} was not found.");
            }

            var subledgerBalance = categoryAccountBalances[accountId];
            var glBalance = glBalances[accountId];
            var difference = subledgerBalance - glBalance;

            lines.Add(new FixedAssetGlReconciliationLineResponse(
                accountId,
                account.Code,
                account.Name,
                accountTypes[accountId],
                decimal.Round(subledgerBalance, 2),
                decimal.Round(glBalance, 2),
                decimal.Round(difference, 2),
                decimal.Round(difference, 2) == 0m));
        }

        var costAccountIds = accountTypes
            .Where(x => x.Value == AssetCostType)
            .Select(x => x.Key)
            .ToHashSet();

        var depreciationAccountIds = accountTypes
            .Where(x => x.Value == AccumulatedDepreciationType)
            .Select(x => x.Key)
            .ToHashSet();

        var fixedAssetCost = categoryAccountBalances
            .Where(x => costAccountIds.Contains(x.Key))
            .Sum(x => x.Value);

        var glAssetCost = glBalances
            .Where(x => costAccountIds.Contains(x.Key))
            .Sum(x => x.Value);

        var accumulatedDepreciation = categoryAccountBalances
            .Where(x => depreciationAccountIds.Contains(x.Key))
            .Sum(x => x.Value);

        var glAccumulatedDepreciation = glBalances
            .Where(x => depreciationAccountIds.Contains(x.Key))
            .Sum(x => x.Value);

        var netBookValue =
            fixedAssetCost - accumulatedDepreciation;

        var glNetBookValue =
            glAssetCost - glAccumulatedDepreciation;

        var costDifference = fixedAssetCost - glAssetCost;

        var depreciationDifference =
            accumulatedDepreciation - glAccumulatedDepreciation;

        var netBookValueDifference =
            netBookValue - glNetBookValue;

        var isReconciled = lines.All(x => x.IsReconciled);

        return new FixedAssetGlReconciliationResponse(
            accountingBookId,
            query.AsOfDate,
            book.CurrencyCode,
            decimal.Round(fixedAssetCost, 2),
            decimal.Round(glAssetCost, 2),
            decimal.Round(costDifference, 2),
            decimal.Round(accumulatedDepreciation, 2),
            decimal.Round(glAccumulatedDepreciation, 2),
            decimal.Round(depreciationDifference, 2),
            decimal.Round(netBookValue, 2),
            decimal.Round(glNetBookValue, 2),
            decimal.Round(netBookValueDifference, 2),
            isReconciled,
            lines);
    }

    private static void RegisterAccount(
        IDictionary<Guid, string> accountTypes,
        Guid accountId,
        string accountType)
    {
        if (accountTypes.TryGetValue(accountId, out var existingType))
        {
            if (existingType != accountType)
            {
                throw new InvalidOperationException(
                    $"Account {accountId} is mapped to conflicting fixed asset account types.");
            }

            return;
        }

        accountTypes[accountId] = accountType;
    }
}

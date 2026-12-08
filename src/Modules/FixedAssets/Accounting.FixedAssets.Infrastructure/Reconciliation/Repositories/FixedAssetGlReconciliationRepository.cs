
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

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        if (query.AsOfDate == default)
            throw new ArgumentException("Reconciliation date is required.");

        var book = await _context.Set<AccountingBook>()
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == accountingBookId,
                cancellationToken);

        if (book is null)
            throw new InvalidOperationException("Accounting book was not found.");

        if (query.CategoryId.HasValue)
        {
            var categoryExists = await _context.Set<FixedAssetCategory>()
                .AsNoTracking()
                .AnyAsync(
                    x => x.TenantId == tenantId
                         && x.CompanyId == companyId
                         && x.AccountingBookId == accountingBookId
                         && x.Id == query.CategoryId.Value,
                    cancellationToken);

            if (!categoryExists)
                throw new InvalidOperationException(
                    "The selected fixed asset category was not found in this accounting book.");
        }

        // Load history before category filtering so the latest snapshot
        // determines the category applicable at the reconciliation date.
        var historyRecords = await _context.Set<FixedAssetBalanceHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.AccountingBookId == accountingBookId
                && x.EffectiveDate <= query.AsOfDate)
            .OrderBy(x => x.FixedAssetId)
            .ThenByDescending(x => x.EffectiveDate)
            .ThenByDescending(x => x.RecordedAtUtc)
            .ToListAsync(cancellationToken);

        var latestSnapshots = historyRecords
            .GroupBy(x => x.FixedAssetId)
            .Select(group => group
                .OrderByDescending(x => x.EffectiveDate)
                .ThenByDescending(x => x.RecordedAtUtc)
                .First())
            .ToList();

        // Verify that current assets acquired by the requested date
        // have historical snapshots.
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

        if (query.CategoryId.HasValue)
        {
            latestSnapshots = latestSnapshots
                .Where(x => x.CategoryId == query.CategoryId.Value)
                .ToList();
        }

        // Build account mappings from historical snapshots.
        var accountTypes = new Dictionary<Guid, string>();

        foreach (var snapshot in latestSnapshots)
        {
            if (snapshot.AssetAccountId == Guid.Empty ||
                snapshot.AccumulatedDepreciationAccountId == Guid.Empty)
            {
                throw new InvalidOperationException(
                    $"Fixed asset {snapshot.FixedAssetId} has invalid historical account mappings.");
            }

            RegisterAccount(
                accountTypes,
                snapshot.AssetAccountId,
                AssetCostType);

            RegisterAccount(
                accountTypes,
                snapshot.AccumulatedDepreciationAccountId,
                AccumulatedDepreciationType);
        }

        var accountIds = accountTypes.Keys.ToHashSet();

        var subledgerBalances = accountIds.ToDictionary(
            id => id,
            _ => 0m);

        foreach (var snapshot in latestSnapshots)
        {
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

            var adjustedAssetCost =
                snapshot.AcquisitionCost
                - snapshot.AccumulatedImpairment
                + snapshot.RevaluationAdjustment;

            if (adjustedAssetCost < 0)
            {
                throw new InvalidOperationException(
                    $"Fixed asset {snapshot.FixedAssetId} has a negative adjusted asset cost.");
            }

            subledgerBalances[snapshot.AssetAccountId] += adjustedAssetCost;

            subledgerBalances[
                snapshot.AccumulatedDepreciationAccountId] +=
                snapshot.AccumulatedDepreciation;
        }

        // Validate historical account ownership through chart and book.
        // Do not require current active/posting status: historical accounts
        // may legitimately have been deactivated after the snapshot.
        var accounts = await (
            from account in _context.Set<Account>().AsNoTracking()
            join chart in _context.Set<ChartOfAccounts>().AsNoTracking()
                on account.ChartOfAccountsId equals chart.Id
            join accountingBook in _context.Set<AccountingBook>().AsNoTracking()
                on chart.AccountingBookId equals accountingBook.Id
            where
                account.TenantId == tenantId
                && accountIds.Contains(account.Id)
                && chart.TenantId == tenantId
                && chart.AccountingBookId == accountingBookId
                && accountingBook.TenantId == tenantId
                && accountingBook.Id == accountingBookId
                && accountingBook.CompanyId == companyId
            select account
        ).ToListAsync(cancellationToken);

        var accountLookup = accounts.ToDictionary(x => x.Id);

        var invalidAccountIds = accountIds
            .Where(id => !accountLookup.ContainsKey(id))
            .ToList();

        if (invalidAccountIds.Count > 0)
        {
            throw new InvalidOperationException(
                $"{invalidAccountIds.Count} historical fixed asset account mapping(s) " +
                "do not belong to this tenant, company, and accounting book.");
        }

        // Load posted and reversed journals for the accounting book.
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
                if (!accountTypes.TryGetValue(
                        line.AccountId,
                        out var accountType))
                {
                    continue;
                }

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

                var movement = accountType == AccumulatedDepreciationType
                    ? credit - debit
                    : debit - credit;

                glBalances[line.AccountId] += movement;
            }
        }

        var lines = new List<FixedAssetGlReconciliationLineResponse>();

        foreach (var accountId in accountIds.OrderBy(x => x))
        {
            var account = accountLookup[accountId];

            var subledgerBalance = subledgerBalances[accountId];
            var glBalance = glBalances[accountId];
            var difference = decimal.Round(
                subledgerBalance - glBalance,
                2);

            lines.Add(new FixedAssetGlReconciliationLineResponse(
                accountId,
                account.Code,
                account.Name,
                accountTypes[accountId],
                decimal.Round(subledgerBalance, 2),
                decimal.Round(glBalance, 2),
                difference,
                difference == 0m));
        }

        var costAccountIds = accountTypes
            .Where(x => x.Value == AssetCostType)
            .Select(x => x.Key)
            .ToHashSet();

        var depreciationAccountIds = accountTypes
            .Where(x => x.Value == AccumulatedDepreciationType)
            .Select(x => x.Key)
            .ToHashSet();

        var fixedAssetCost = subledgerBalances
            .Where(x => costAccountIds.Contains(x.Key))
            .Sum(x => x.Value);

        var glAssetCost = glBalances
            .Where(x => costAccountIds.Contains(x.Key))
            .Sum(x => x.Value);

        var accumulatedDepreciation = subledgerBalances
            .Where(x => depreciationAccountIds.Contains(x.Key))
            .Sum(x => x.Value);

        var glAccumulatedDepreciation = glBalances
            .Where(x => depreciationAccountIds.Contains(x.Key))
            .Sum(x => x.Value);

        var netBookValue = fixedAssetCost - accumulatedDepreciation;
        var glNetBookValue = glAssetCost - glAccumulatedDepreciation;

        var costDifference = fixedAssetCost - glAssetCost;
        var depreciationDifference =
            accumulatedDepreciation - glAccumulatedDepreciation;
        var netBookValueDifference = netBookValue - glNetBookValue;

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
            lines.All(x => x.IsReconciled),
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

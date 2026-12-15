
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Ledger.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipFinancialReconciliationService
    : IFixedAssetCipFinancialReconciliationService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;
    private readonly IFixedAssetCipCapitalizationApprovalRepository _approvalRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IJournalEntryRepository _journalRepository;
    private readonly ILedgerAccountBalanceRepository _ledgerBalanceRepository;

    public FixedAssetCipFinancialReconciliationService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository,
        IFixedAssetCipCapitalizationApprovalRepository approvalRepository,
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IJournalEntryRepository journalRepository,
        ILedgerAccountBalanceRepository ledgerBalanceRepository)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
        _approvalRepository = approvalRepository;
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
        _journalRepository = journalRepository;
        _ledgerBalanceRepository = ledgerBalanceRepository;
    }

    public async Task<FixedAssetCipFinancialReconciliationResponse>
        ReconcileProjectAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid fiscalPeriodId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            fiscalPeriodId == Guid.Empty ||
            projectId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, fiscal period, and project IDs are required.");
        }

        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        var costs = await _costRepository.GetByProjectAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        if (costs.Count == 0)
            throw new InvalidOperationException(
                "The CIP project has no costs to reconcile.");

        if (costs.Any(x =>
            !string.Equals(
                x.CurrencyCode,
                project.CurrencyCode,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "CIP cost currencies do not match the project currency.");
        }

        var totalAccumulatedCost = decimal.Round(
            costs.Sum(x => x.Amount), 2);

        var capitalizedAssetIds = costs
            .Where(x => x.CapitalizedFixedAssetId.HasValue)
            .Select(x => x.CapitalizedFixedAssetId!.Value)
            .Distinct()
            .ToList();

        if (capitalizedAssetIds.Count != 1 ||
            costs.Any(x => !x.IsCapitalized))
        {
            throw new InvalidOperationException(
                "All project costs must be capitalized to the same fixed asset before financial reconciliation.");
        }

        var assetId = capitalizedAssetIds[0];

        var asset = await _assetRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            assetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException(
                "The capitalized fixed asset was not found.");

        var approvals = await _approvalRepository.GetByProjectAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        var consumedApproval = approvals.FirstOrDefault(x =>
            x.CapitalizedFixedAssetId == assetId &&
            x.ConsumedAtUtc.HasValue &&
            x.CapitalizationJournalEntryId.HasValue);

        if (consumedApproval is null)
            throw new InvalidOperationException(
                "A consumed capitalization approval for this asset was not found.");

        var journal = await _journalRepository.GetByIdAsync(
            consumedApproval.CapitalizationJournalEntryId!.Value,
            tenantId,
            cancellationToken);

        if (journal is null)
            throw new InvalidOperationException(
                "The capitalization journal entry was not found.");

        var category = await _categoryRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            asset.CategoryId,
            cancellationToken);

        if (category is null)
            throw new InvalidOperationException(
                "The fixed asset category was not found.");

        var ledgerBalance = await _ledgerBalanceRepository.GetAsync(
            tenantId,
            accountingBookId,
            fiscalPeriodId,
            category.ConstructionInProgressAccountId,
            project.CurrencyCode,
            cancellationToken);

        var cipGeneralLedgerBalance = ledgerBalance is null
            ? 0m
            : ledgerBalance.ClosingDebit - ledgerBalance.ClosingCredit;

        var approvedCapitalizationAmount =
            consumedApproval.RequestedAmount;

        var capitalizedFixedAssetCost = asset.AcquisitionCost;

        var journalDebit = journal.GetTotalDebits();
        var journalCredit = journal.GetTotalCredits();

        var costToApprovalVariance = decimal.Round(
            totalAccumulatedCost - approvedCapitalizationAmount, 2);

        var approvalToAssetVariance = decimal.Round(
            approvedCapitalizationAmount - capitalizedFixedAssetCost, 2);

        var journalBalanceVariance = decimal.Round(
            journalDebit - journalCredit, 2);

        var journalIsPosted = journal.Status == JournalStatus.Posted;

        var isReconciled =
            journalIsPosted &&
            costs.All(x => x.IsCapitalized) &&
            costToApprovalVariance == 0m &&
            approvalToAssetVariance == 0m &&
            journalBalanceVariance == 0m;

        return new FixedAssetCipFinancialReconciliationResponse(
            project.Id,
            project.ProjectCode,
            project.ProjectName,
            project.CurrencyCode,
            totalAccumulatedCost,
            approvedCapitalizationAmount,
            capitalizedFixedAssetCost,
            cipGeneralLedgerBalance,
            journalDebit,
            journalCredit,
            costToApprovalVariance,
            approvalToAssetVariance,
            journalBalanceVariance,
            journalIsPosted,
            true,
            isReconciled,
            DateTime.UtcNow);
    }
}

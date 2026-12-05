
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class PostFixedAssetTransferService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetIntercompanySettingsRepository _settingsRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly RecordFixedAssetBalanceHistoryService _balanceHistoryService;
    private readonly IUnitOfWork _unitOfWork;

    public PostFixedAssetTransferService(
        IFixedAssetRepository assetRepository,
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetIntercompanySettingsRepository settingsRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalEntryService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService,
        IAssetRevaluationRepository revaluationRepository,
        RecordFixedAssetBalanceHistoryService balanceHistoryService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _transferRepository = transferRepository;
        _categoryRepository = categoryRepository;
        _settingsRepository = settingsRepository;
        _auditLogRepository = auditLogRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalEntryService = createJournalEntryService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
        _revaluationRepository = revaluationRepository;
        _balanceHistoryService = balanceHistoryService;
        _unitOfWork = unitOfWork;
    }

    public Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid sourceCompanyId,
        Guid sourceAccountingBookId,
        Guid transferId,
        Guid userId,
        DateOnly postingDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (sourceCompanyId == Guid.Empty)
            throw new ArgumentException("Source company ID is required.");

        if (sourceAccountingBookId == Guid.Empty)
            throw new ArgumentException("Source accounting book ID is required.");

        if (transferId == Guid.Empty)
            throw new ArgumentException("Transfer ID is required.");

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        return _unitOfWork.ExecuteInTransactionAsync<Guid>(
            async ct =>
            {
                var transfer = await _transferRepository.GetForUpdateAsync(
                    tenantId,
                    sourceCompanyId,
                    sourceAccountingBookId,
                    transferId,
                    ct);

                if (transfer is null)
                    throw new InvalidOperationException(
                        "Fixed asset transfer was not found.");

                if (transfer.Status != FixedAssetTransferStatus.Approved)
                    throw new InvalidOperationException(
                        "Only approved transfers can be posted.");

                if (transfer.ValuationMethod !=
                    FixedAssetTransferValuationMethod.NetBookValue)
                {
                    throw new InvalidOperationException(
                        "Posting transfers using AgreedTransferValue or FairValue is currently disabled. " +
                        "Only NetBookValue transfers can be posted until the accounting treatment is configured.");
                }

                if (postingDate != transfer.TransferDate)
                    throw new InvalidOperationException(
                        "Posting date must match the transfer date.");

                var destinationCompanyId = transfer.ToCompanyId;
                var destinationBookId = transfer.ToAccountingBookId;

                if (!destinationBookId.HasValue ||
                    destinationBookId.Value == Guid.Empty)
                {
                    throw new InvalidOperationException(
                        "Destination accounting book is required.");
                }

                if (!transfer.ToCategoryId.HasValue ||
                    transfer.ToCategoryId.Value == Guid.Empty)
                {
                    throw new InvalidOperationException(
                        "Destination asset category is required.");
                }

                var asset = await _assetRepository.GetForUpdateAsync(
                    tenantId,
                    sourceCompanyId,
                    sourceAccountingBookId,
                    transfer.FixedAssetId,
                    ct);

                if (asset is null)
                    throw new InvalidOperationException(
                        "The fixed asset was not found in the source company.");

                if (asset.CompanyId != sourceCompanyId ||
                    asset.AccountingBookId != sourceAccountingBookId)
                {
                    throw new InvalidOperationException(
                        "The asset does not belong to the specified source company and accounting book.");
                }

                if (asset.Status != Domain.Assets.Enums.FixedAssetStatus.Active &&
                    asset.Status != Domain.Assets.Enums.FixedAssetStatus.FullyDepreciated)
                {
                    throw new InvalidOperationException(
                        "Only active or fully depreciated assets can be transferred.");
                }

                if (asset.CategoryId == Guid.Empty)
                    throw new InvalidOperationException(
                        "The asset has no valid source category.");

                if (postingDate < asset.AcquisitionDate ||
                    (asset.CapitalizationDate.HasValue &&
                     postingDate < asset.CapitalizationDate.Value))
                {
                    throw new InvalidOperationException(
                        "Transfer date cannot be before acquisition or capitalization.");
                }

                var previousCompanyId = asset.CompanyId;
                var previousAccountingBookId = asset.AccountingBookId;
                var previousCategoryId = asset.CategoryId;

                var sourceCategory =
                    await _categoryRepository.GetByIdAsync(
                        tenantId,
                        sourceCompanyId,
                        sourceAccountingBookId,
                        asset.CategoryId,
                        ct);

                if (sourceCategory is null || !sourceCategory.IsActive)
                    throw new InvalidOperationException(
                        "The source asset category is missing or inactive.");

                var destinationCategory =
                    await _categoryRepository.GetByIdAsync(
                        tenantId,
                        destinationCompanyId,
                        destinationBookId.Value,
                        transfer.ToCategoryId.Value,
                        ct);

                if (destinationCategory is null ||
                    !destinationCategory.IsActive)
                {
                    throw new InvalidOperationException(
                        "The destination asset category is missing or inactive.");
                }

                var sourceSettings =
                    await _settingsRepository.GetByCompanyAndBookAsync(
                        tenantId,
                        sourceCompanyId,
                        sourceAccountingBookId,
                        ct);

                var destinationSettings =
                    await _settingsRepository.GetByCompanyAndBookAsync(
                        tenantId,
                        destinationCompanyId,
                        destinationBookId.Value,
                        ct);

                if (sourceSettings is null || !sourceSettings.IsActive)
                    throw new InvalidOperationException(
                        "Active intercompany settings are required for the source company and book.");

                if (destinationSettings is null ||
                    !destinationSettings.IsActive)
                {
                    throw new InvalidOperationException(
                        "Active intercompany settings are required for the destination company and book.");
                }

                var acquisitionCost = asset.AcquisitionCost;
                var accumulatedDepreciation = asset.AccumulatedDepreciation;
                var accumulatedImpairment = asset.AccumulatedImpairment;
                var revaluationAdjustment = asset.RevaluationAdjustment;
                var netBookValue = asset.NetBookValue;

                if (acquisitionCost <= 0 ||
                    accumulatedDepreciation < 0 ||
                    accumulatedImpairment < 0 ||
                    netBookValue < 0)
                {
                    throw new InvalidOperationException(
                        "The asset has invalid cost, depreciation, impairment, or net book value.");
                }

                if (accumulatedDepreciation > acquisitionCost)
                    throw new InvalidOperationException(
                        "Accumulated depreciation cannot exceed acquisition cost.");

                var currencyCode = asset.CurrencyCode;

                var sourceJournal = new JournalEntry(
                    tenantId,
                    sourceCompanyId,
                    sourceAccountingBookId,
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        sourceAccountingBookId,
                        postingDate,
                        ct),
                    $"Intercompany transfer of asset {asset.AssetCode} - {transfer.Id}",
                    postingDate,
                    JournalType.Adjustment,
                    JournalSource.FixedAssets);

                if (accumulatedDepreciation > 0)
                {
                    sourceJournal.AddLine(
                        sourceCategory.AccumulatedDepreciationAccountId,
                        $"Transfer accumulated depreciation - {asset.AssetCode}",
                        new Money(accumulatedDepreciation, currencyCode),
                        new Money(0, currencyCode),
                        CashFlowActivity.Excluded);
                }

                if (netBookValue > 0)
                {
                    sourceJournal.AddLine(
                        sourceSettings.DueFromAccountId,
                        $"Intercompany due from - {asset.AssetCode}",
                        new Money(netBookValue, currencyCode),
                        new Money(0, currencyCode),
                        CashFlowActivity.Excluded);
                }

                sourceJournal.AddLine(
                    sourceCategory.AssetAccountId,
                    $"Transfer asset cost - {asset.AssetCode}",
                    new Money(0, currencyCode),
                    new Money(acquisitionCost, currencyCode),
                    CashFlowActivity.Excluded);

                var destinationJournal = new JournalEntry(
                    tenantId,
                    destinationCompanyId,
                    destinationBookId.Value,
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        destinationBookId.Value,
                        postingDate,
                        ct),
                    $"Intercompany receipt of asset {asset.AssetCode} - {transfer.Id}",
                    postingDate,
                    JournalType.Adjustment,
                    JournalSource.FixedAssets);

                destinationJournal.AddLine(
                    destinationCategory.AssetAccountId,
                    $"Recognize transferred asset cost - {asset.AssetCode}",
                    new Money(acquisitionCost, currencyCode),
                    new Money(0, currencyCode),
                    CashFlowActivity.Excluded);

                if (accumulatedDepreciation > 0)
                {
                    destinationJournal.AddLine(
                        destinationCategory.AccumulatedDepreciationAccountId,
                        $"Recognize accumulated depreciation - {asset.AssetCode}",
                        new Money(0, currencyCode),
                        new Money(accumulatedDepreciation, currencyCode),
                        CashFlowActivity.Excluded);
                }

                if (netBookValue > 0)
                {
                    destinationJournal.AddLine(
                        destinationSettings.DueToAccountId,
                        $"Intercompany due to - {asset.AssetCode}",
                        new Money(0, currencyCode),
                        new Money(netBookValue, currencyCode),
                        CashFlowActivity.Excluded);
                }

                await CreateAndPostJournalAsync(
                    sourceJournal,
                    tenantId,
                    userId,
                    ct);

                await CreateAndPostJournalAsync(
                    destinationJournal,
                    tenantId,
                    userId,
                    ct);

                // Record the source-book snapshot before ownership changes.
                await _balanceHistoryService.ExecuteAsync(
                    tenantId,
                    sourceCompanyId,
                    sourceAccountingBookId,
                    asset.Id,
                    postingDate,
                    "TransferOut",
                    sourceJournal.Id,
                    ct);

                asset.TransferOwnership(
                    destinationCompanyId,
                    destinationBookId.Value,
                    transfer.ToCategoryId.Value,
                    postingDate);

                transfer.Post(
                    sourceJournal.Id,
                    destinationJournal.Id);

                // Record the destination-book snapshot after ownership changes.
                await _balanceHistoryService.ExecuteAsync(
                    tenantId,
                    destinationCompanyId,
                    destinationBookId.Value,
                    asset.Id,
                    postingDate,
                    "TransferIn",
                    destinationJournal.Id,
                    ct);

                var newAcquisitionCost = asset.AcquisitionCost;
                var newAccumulatedDepreciation = asset.AccumulatedDepreciation;
                var newAccumulatedImpairment = asset.AccumulatedImpairment;
                var newRevaluationAdjustment = asset.RevaluationAdjustment;
                var newNetBookValue = asset.NetBookValue;

                var auditLog = new FixedAssetTransferAuditLog(
                    tenantId: tenantId,
                    transferId: transfer.Id,
                    action: FixedAssetTransferAuditAction.Posted,
                    performedByUserId: userId,
                    reason: transfer.Reason,
                    previousCompanyId: previousCompanyId,
                    newCompanyId: asset.CompanyId,
                    previousAccountingBookId: previousAccountingBookId,
                    newAccountingBookId: asset.AccountingBookId,
                    previousCategoryId: previousCategoryId,
                    newCategoryId: asset.CategoryId,
                    sourceJournalEntryId: sourceJournal.Id,
                    destinationJournalEntryId: destinationJournal.Id,
                    previousValuationMethod: transfer.ValuationMethod,
                    newValuationMethod: transfer.ValuationMethod,
                    previousTransferValue: transfer.TransferValue,
                    newTransferValue: transfer.TransferValue,
                    previousAcquisitionCost: acquisitionCost,
                    previousAccumulatedDepreciation: accumulatedDepreciation,
                    previousAccumulatedImpairment: accumulatedImpairment,
                    previousRevaluationAdjustment: revaluationAdjustment,
                    previousNetBookValue: netBookValue,
                    newAcquisitionCost: newAcquisitionCost,
                    newAccumulatedDepreciation: newAccumulatedDepreciation,
                    newAccumulatedImpairment: newAccumulatedImpairment,
                    newRevaluationAdjustment: newRevaluationAdjustment,
                    newNetBookValue: newNetBookValue);

                await _auditLogRepository.AddAsync(auditLog, ct);

                await _assetRepository.SaveChangesAsync(ct);
                await _transferRepository.SaveChangesAsync(ct);

                return transfer.Id;
            },
            cancellationToken);
    }

    private async Task CreateAndPostJournalAsync(
        JournalEntry journal,
        Guid tenantId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        await _createJournalEntryService.ExecuteWithinTransactionAsync(
            journal,
            tenantId,
            userId,
            cancellationToken);

        await _submitJournalService.ExecuteWithinTransactionAsync(
            journal.Id,
            tenantId,
            userId,
            cancellationToken);

        await _approveJournalService.ExecuteWithinTransactionAsync(
            journal.Id,
            tenantId,
            userId,
            cancellationToken);

        await _postJournalService.ExecuteWithinTransactionAsync(
            journal.Id,
            tenantId,
            userId,
            cancellationToken);
    }
}

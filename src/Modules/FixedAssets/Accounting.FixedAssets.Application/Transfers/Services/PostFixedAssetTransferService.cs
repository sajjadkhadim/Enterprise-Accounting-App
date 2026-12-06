
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Common.Interfaces;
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
    private readonly IJournalAccountValidator _journalAccountValidator;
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
        IJournalAccountValidator journalAccountValidator,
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
        _journalAccountValidator = journalAccountValidator;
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

                var acquisitionCost = asset.AcquisitionCost;
                var accumulatedDepreciation = asset.AccumulatedDepreciation;
                var accumulatedImpairment = asset.AccumulatedImpairment;
                var revaluationAdjustment = asset.RevaluationAdjustment;
                var netBookValue = asset.NetBookValue;

                var adjustedAssetCost = decimal.Round(
                    acquisitionCost - accumulatedImpairment + revaluationAdjustment,
                    2,
                    MidpointRounding.AwayFromZero);

                if (acquisitionCost <= 0 ||
                    accumulatedDepreciation < 0 ||
                    accumulatedImpairment < 0 ||
                    adjustedAssetCost < 0 ||
                    netBookValue < 0)
                {
                    throw new InvalidOperationException(
                        "The asset has invalid cost, depreciation, impairment, revaluation, or net book value.");
                }

                if (accumulatedDepreciation > adjustedAssetCost)
                    throw new InvalidOperationException(
                        "Accumulated depreciation cannot exceed adjusted asset cost.");

                var calculatedNetBookValue = decimal.Round(
                    adjustedAssetCost - accumulatedDepreciation,
                    2,
                    MidpointRounding.AwayFromZero);

                if (calculatedNetBookValue != decimal.Round(netBookValue, 2))
                {
                    throw new InvalidOperationException(
                        "The asset balances are inconsistent. Adjusted asset cost less accumulated depreciation must equal net book value.");
                }

                JournalEntry? sourceJournal = null;
                JournalEntry? destinationJournal = null;

                // Create journals only when there is an actual GL balance to transfer.
                if (adjustedAssetCost > 0)
                {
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

                    // Validate all source and destination account mappings.
                    await ValidateAccountTypeAsync(
                        tenantId,
                        sourceCompanyId,
                        sourceAccountingBookId,
                        sourceCategory.AssetAccountId,
                        AccountType.Asset,
                        "Source asset account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        sourceCompanyId,
                        sourceAccountingBookId,
                        sourceCategory.AccumulatedDepreciationAccountId,
                        AccountType.Asset,
                        "Source accumulated depreciation account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        destinationCompanyId,
                        destinationBookId.Value,
                        destinationCategory.AssetAccountId,
                        AccountType.Asset,
                        "Destination asset account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        destinationCompanyId,
                        destinationBookId.Value,
                        destinationCategory.AccumulatedDepreciationAccountId,
                        AccountType.Asset,
                        "Destination accumulated depreciation account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        sourceCompanyId,
                        sourceAccountingBookId,
                        sourceSettings.DueFromAccountId,
                        AccountType.Asset,
                        "Source intercompany Due From account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        destinationCompanyId,
                        destinationBookId.Value,
                        destinationSettings.DueToAccountId,
                        AccountType.Liability,
                        "Destination intercompany Due To account",
                        ct);

                    var currencyCode = asset.CurrencyCode;

                    sourceJournal = new JournalEntry(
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
                        $"Transfer adjusted asset cost - {asset.AssetCode}",
                        new Money(0, currencyCode),
                        new Money(adjustedAssetCost, currencyCode),
                        CashFlowActivity.Excluded);

                    destinationJournal = new JournalEntry(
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
                        $"Recognize transferred adjusted asset cost - {asset.AssetCode}",
                        new Money(adjustedAssetCost, currencyCode),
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

                    if (!sourceJournal.IsBalanced() ||
                        !destinationJournal.IsBalanced())
                    {
                        throw new InvalidOperationException(
                            "The fixed asset transfer journals are not balanced.");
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
                }
                else if (netBookValue != 0 ||
                         accumulatedDepreciation != 0)
                {
                    throw new InvalidOperationException(
                        "A zero adjusted-cost transfer must also have zero accumulated depreciation and net book value.");
                }

                // Record source history before changing ownership.
                await _balanceHistoryService.ExecuteAsync(
                    tenantId,
                    sourceCompanyId,
                    sourceAccountingBookId,
                    asset.Id,
                    postingDate,
                    "TransferOut",
                    sourceJournal?.Id,
                    ct);

                asset.TransferOwnership(
                    destinationCompanyId,
                    destinationBookId.Value,
                    transfer.ToCategoryId.Value,
                    postingDate);

                if (sourceJournal is not null &&
                    destinationJournal is not null)
                {
                    transfer.Post(
                        sourceJournal.Id,
                        destinationJournal.Id);
                }
                else
                {
                    transfer.PostWithoutJournalEntries();
                }

                // Record destination history after changing ownership.
                await _balanceHistoryService.ExecuteAsync(
                    tenantId,
                    destinationCompanyId,
                    destinationBookId.Value,
                    asset.Id,
                    postingDate,
                    "TransferIn",
                    destinationJournal?.Id,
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
                    sourceJournalEntryId: sourceJournal?.Id,
                    destinationJournalEntryId: destinationJournal?.Id,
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

    private async Task ValidateAccountTypeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        AccountType expectedType,
        string accountDescription,
        CancellationToken cancellationToken)
    {
        var isValid = await _journalAccountValidator
            .IsValidPostingAccountOfTypeAsync(
                tenantId,
                companyId,
                accountingBookId,
                accountId,
                expectedType,
                cancellationToken);

        if (!isValid)
        {
            throw new InvalidOperationException(
                $"{accountDescription} must be an active posting account " +
                $"of type {expectedType} in the selected accounting book.");
        }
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

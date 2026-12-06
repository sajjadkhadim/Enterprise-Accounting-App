
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class ReverseFixedAssetTransferService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IFixedAssetIntercompanySettingsRepository _settingsRepository;
    private readonly IJournalAccountValidator _journalAccountValidator;
    private readonly IJournalEntryRepository _journalRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;
    private readonly RecordFixedAssetBalanceHistoryService _balanceHistoryService;
    private readonly IUnitOfWork _unitOfWork;

    public ReverseFixedAssetTransferService(
        IFixedAssetRepository assetRepository,
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IFixedAssetIntercompanySettingsRepository settingsRepository,
        IJournalAccountValidator journalAccountValidator,
        IJournalEntryRepository journalRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService,
        RecordFixedAssetBalanceHistoryService balanceHistoryService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _transferRepository = transferRepository;
        _auditLogRepository = auditLogRepository;
        _categoryRepository = categoryRepository;
        _depreciationRepository = depreciationRepository;
        _settingsRepository = settingsRepository;
        _journalAccountValidator = journalAccountValidator;
        _journalRepository = journalRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalService = createJournalService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
        _balanceHistoryService = balanceHistoryService;
        _unitOfWork = unitOfWork;
    }

    public Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid sourceCompanyId,
        Guid sourceAccountingBookId,
        Guid transferId,
        Guid userId,
        ReverseFixedAssetTransferRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(
            tenantId,
            sourceCompanyId,
            sourceAccountingBookId,
            transferId,
            userId,
            request);

        return _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var transfer =
                    await _transferRepository.GetForUpdateAsync(
                        tenantId,
                        sourceCompanyId,
                        sourceAccountingBookId,
                        transferId,
                        ct);

                if (transfer is null)
                    throw new KeyNotFoundException(
                        "Fixed asset transfer was not found.");

                if (transfer.Status != FixedAssetTransferStatus.Posted)
                    throw new InvalidOperationException(
                        "Only posted fixed asset transfers can be reversed.");

                if (!transfer.FromCategoryId.HasValue ||
                    transfer.FromCategoryId.Value == Guid.Empty)
                {
                    throw new InvalidOperationException(
                        "The original source asset category is missing. It must be restored before reversing this transfer.");
                }

                if (!transfer.ToAccountingBookId.HasValue ||
                    !transfer.ToCategoryId.HasValue)
                {
                    throw new InvalidOperationException(
                        "Destination accounting book and category information are required.");
                }

                if (request.ReversalDate < transfer.TransferDate)
                    throw new InvalidOperationException(
                        "Reversal date cannot be earlier than the original transfer date.");

                var hasSourceJournal =
                    transfer.SourceJournalEntryId.HasValue;

                var hasDestinationJournal =
                    transfer.DestinationJournalEntryId.HasValue;

                if (hasSourceJournal != hasDestinationJournal)
                {
                    throw new InvalidOperationException(
                        "The transfer has incomplete original journal references. Both original journals must exist, or neither must exist.");
                }

                if (hasSourceJournal != transfer.JournalEntryId.HasValue)
                {
                    throw new InvalidOperationException(
                        "The transfer's primary journal reference is inconsistent with its source and destination journal references.");
                }

                var destinationBookId =
                    transfer.ToAccountingBookId.Value;

                var asset = await _assetRepository.GetForUpdateAsync(
                    tenantId,
                    transfer.ToCompanyId,
                    destinationBookId,
                    transfer.FixedAssetId,
                    ct);

                if (asset is null)
                    throw new InvalidOperationException(
                        "The transferred asset could not be found in the destination company and accounting book.");

                if (asset.Status != FixedAssetStatus.Active &&
                    asset.Status != FixedAssetStatus.FullyDepreciated)
                {
                    throw new InvalidOperationException(
                        "Only active or fully depreciated assets can have their transfer reversed.");
                }

                var draftsToCancel =
                    (await _depreciationRepository.GetDraftsForUpdateAsync(
                        tenantId,
                        asset.Id,
                        ct))
                    .Where(x => x.PeriodEndDate > transfer.TransferDate)
                    .ToList();

                foreach (var depreciation in draftsToCancel)
                {
                    if (depreciation.JournalEntryId.HasValue)
                    {
                        throw new InvalidOperationException(
                            "A draft depreciation entry after the transfer date is associated with a journal. Resolve that journal through the journal workflow before reversing the transfer.");
                    }

                    depreciation.Cancel();
                }

                if (draftsToCancel.Count > 0)
                    await _depreciationRepository.SaveChangesAsync(ct);

                var hasDepreciationAfterTransfer =
                    await _depreciationRepository.HasRecordsAfterDateAsync(
                        tenantId,
                        asset.Id,
                        transfer.TransferDate,
                        ct);

                if (hasDepreciationAfterTransfer)
                {
                    throw new InvalidOperationException(
                        "The transfer cannot be reversed because depreciation records exist after the original transfer date. Reverse the posted depreciation entries first.");
                }

                var sourceCategory =
                    await _categoryRepository.GetByIdAsync(
                        tenantId,
                        transfer.FromCompanyId,
                        sourceAccountingBookId,
                        transfer.FromCategoryId.Value,
                        ct);

                if (sourceCategory is null)
                    throw new InvalidOperationException(
                        "The original source asset category could not be found.");

                var destinationCategory =
                    await _categoryRepository.GetByIdAsync(
                        tenantId,
                        transfer.ToCompanyId,
                        destinationBookId,
                        transfer.ToCategoryId.Value,
                        ct);

                if (destinationCategory is null)
                    throw new InvalidOperationException(
                        "The original destination asset category could not be found.");

                JournalEntry? sourceReversal = null;
                JournalEntry? destinationReversal = null;

                // Journal-backed transfers retain the normal journal reversal workflow.
                if (hasSourceJournal && hasDestinationJournal)
                {
                    var sourceJournal =
                        await _journalRepository.GetForUpdateAsync(
                            transfer.SourceJournalEntryId!.Value,
                            tenantId,
                            ct);

                    var destinationJournal =
                        await _journalRepository.GetForUpdateAsync(
                            transfer.DestinationJournalEntryId!.Value,
                            tenantId,
                            ct);

                    if (sourceJournal is null ||
                        destinationJournal is null)
                    {
                        throw new InvalidOperationException(
                            "One or both original transfer journals could not be found.");
                    }

                    ValidateOriginalJournal(
                        sourceJournal,
                        transfer.FromCompanyId,
                        sourceAccountingBookId);

                    ValidateOriginalJournal(
                        destinationJournal,
                        transfer.ToCompanyId,
                        destinationBookId);

                    if (sourceJournal.ReversedByJournalEntryId.HasValue ||
                        destinationJournal.ReversedByJournalEntryId.HasValue)
                    {
                        throw new InvalidOperationException(
                            "One or both original transfer journals have already been reversed.");
                    }

                    // Retrieve the intercompany mappings used by the original transfer.
                    var sourceSettings =
                        await _settingsRepository.GetByCompanyAndBookAsync(
                            tenantId,
                            transfer.FromCompanyId,
                            sourceAccountingBookId,
                            ct);

                    var destinationSettings =
                        await _settingsRepository.GetByCompanyAndBookAsync(
                            tenantId,
                            transfer.ToCompanyId,
                            destinationBookId,
                            ct);

                    if (sourceSettings is null || !sourceSettings.IsActive)
                        throw new InvalidOperationException(
                            "Active intercompany settings are required for the original source company and book.");

                    if (destinationSettings is null ||
                        !destinationSettings.IsActive)
                    {
                        throw new InvalidOperationException(
                            "Active intercompany settings are required for the original destination company and book.");
                    }

                    // Validate all six original account mappings.
                    await ValidateAccountTypeAsync(
                        tenantId,
                        transfer.FromCompanyId,
                        sourceAccountingBookId,
                        sourceCategory.AssetAccountId,
                        AccountType.Asset,
                        "Source asset account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        transfer.FromCompanyId,
                        sourceAccountingBookId,
                        sourceCategory.AccumulatedDepreciationAccountId,
                        AccountType.Asset,
                        "Source accumulated depreciation account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        transfer.ToCompanyId,
                        destinationBookId,
                        destinationCategory.AssetAccountId,
                        AccountType.Asset,
                        "Destination asset account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        transfer.ToCompanyId,
                        destinationBookId,
                        destinationCategory.AccumulatedDepreciationAccountId,
                        AccountType.Asset,
                        "Destination accumulated depreciation account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        transfer.FromCompanyId,
                        sourceAccountingBookId,
                        sourceSettings.DueFromAccountId,
                        AccountType.Asset,
                        "Source intercompany Due From account",
                        ct);

                    await ValidateAccountTypeAsync(
                        tenantId,
                        transfer.ToCompanyId,
                        destinationBookId,
                        destinationSettings.DueToAccountId,
                        AccountType.Liability,
                        "Destination intercompany Due To account",
                        ct);

                    var sourceReversalNumber =
                        await _journalNumberGenerator.GenerateNextAsync(
                            tenantId,
                            sourceAccountingBookId,
                            request.ReversalDate,
                            ct);

                    var destinationReversalNumber =
                        await _journalNumberGenerator.GenerateNextAsync(
                            tenantId,
                            destinationBookId,
                            request.ReversalDate,
                            ct);

                    sourceReversal = JournalEntry.CreateReversal(
                        sourceJournal,
                        sourceReversalNumber,
                        request.ReversalDate);

                    destinationReversal = JournalEntry.CreateReversal(
                        destinationJournal,
                        destinationReversalNumber,
                        request.ReversalDate);

                    sourceReversal.UpdateDescription(
                        $"Fixed asset transfer reversal: {request.Reason.Trim()}");

                    destinationReversal.UpdateDescription(
                        $"Fixed asset transfer reversal: {request.Reason.Trim()}");

                    await CreateAndPostReversalAsync(
                        sourceReversal,
                        tenantId,
                        userId,
                        ct);

                    await CreateAndPostReversalAsync(
                        destinationReversal,
                        tenantId,
                        userId,
                        ct);
                }

                var previousCompanyId = asset.CompanyId;
                var previousAccountingBookId = asset.AccountingBookId;
                var previousCategoryId = asset.CategoryId;

                var previousAcquisitionCost = asset.AcquisitionCost;
                var previousAccumulatedDepreciation =
                    asset.AccumulatedDepreciation;
                var previousAccumulatedImpairment =
                    asset.AccumulatedImpairment;
                var previousRevaluationAdjustment =
                    asset.RevaluationAdjustment;
                var previousNetBookValue = asset.NetBookValue;

                // Record destination-book balance before ownership is restored.
                await _balanceHistoryService.ExecuteAsync(
                    tenantId,
                    previousCompanyId,
                    previousAccountingBookId,
                    asset.Id,
                    request.ReversalDate,
                    "TransferOut",
                    destinationReversal?.Id,
                    ct);

                asset.TransferOwnership(
                    transfer.FromCompanyId,
                    sourceAccountingBookId,
                    transfer.FromCategoryId.Value,
                    request.ReversalDate);

                if (sourceReversal is not null &&
                    destinationReversal is not null)
                {
                    transfer.Reverse(
                        sourceReversal.Id,
                        destinationReversal.Id);
                }
                else
                {
                    transfer.ReverseWithoutJournalEntries();
                }

                // Record restored source-book balance.
                await _balanceHistoryService.ExecuteAsync(
                    tenantId,
                    transfer.FromCompanyId,
                    sourceAccountingBookId,
                    asset.Id,
                    request.ReversalDate,
                    "TransferIn",
                    sourceReversal?.Id,
                    ct);

                var newAcquisitionCost = asset.AcquisitionCost;
                var newAccumulatedDepreciation =
                    asset.AccumulatedDepreciation;
                var newAccumulatedImpairment =
                    asset.AccumulatedImpairment;
                var newRevaluationAdjustment =
                    asset.RevaluationAdjustment;
                var newNetBookValue = asset.NetBookValue;

                var auditLog = new FixedAssetTransferAuditLog(
                    tenantId: tenantId,
                    transferId: transfer.Id,
                    action: FixedAssetTransferAuditAction.Reversed,
                    performedByUserId: userId,
                    reason: request.Reason,
                    previousCompanyId: previousCompanyId,
                    newCompanyId: asset.CompanyId,
                    previousAccountingBookId: previousAccountingBookId,
                    newAccountingBookId: asset.AccountingBookId,
                    previousCategoryId: previousCategoryId,
                    newCategoryId: asset.CategoryId,
                    sourceJournalEntryId: transfer.SourceJournalEntryId,
                    destinationJournalEntryId: transfer.DestinationJournalEntryId,
                    sourceReversalJournalEntryId: sourceReversal?.Id,
                    destinationReversalJournalEntryId: destinationReversal?.Id,
                    previousValuationMethod: transfer.ValuationMethod,
                    newValuationMethod: transfer.ValuationMethod,
                    previousTransferValue: transfer.TransferValue,
                    newTransferValue: transfer.TransferValue,
                    previousAcquisitionCost: previousAcquisitionCost,
                    previousAccumulatedDepreciation: previousAccumulatedDepreciation,
                    previousAccumulatedImpairment: previousAccumulatedImpairment,
                    previousRevaluationAdjustment: previousRevaluationAdjustment,
                    previousNetBookValue: previousNetBookValue,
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

    private async Task CreateAndPostReversalAsync(
        JournalEntry reversal,
        Guid tenantId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        await _createJournalService.ExecuteWithinTransactionAsync(
            reversal,
            tenantId,
            userId,
            cancellationToken);

        await _submitJournalService.ExecuteWithinTransactionAsync(
            reversal.Id,
            tenantId,
            userId,
            cancellationToken);

        await _approveJournalService.ExecuteWithinTransactionAsync(
            reversal.Id,
            tenantId,
            userId,
            cancellationToken);

        await _postJournalService.ExecuteWithinTransactionAsync(
            reversal.Id,
            tenantId,
            userId,
            cancellationToken);
    }

    private static void ValidateOriginalJournal(
        JournalEntry journal,
        Guid expectedCompanyId,
        Guid expectedBookId)
    {
        if (journal.Status != JournalStatus.Posted)
            throw new InvalidOperationException(
                "Both original transfer journals must still be posted.");

        if (journal.CompanyId != expectedCompanyId ||
            journal.AccountingBookId != expectedBookId)
        {
            throw new InvalidOperationException(
                "An original transfer journal belongs to an unexpected company or accounting book.");
        }

        if (journal.JournalSource != JournalSource.FixedAssets)
            throw new InvalidOperationException(
                "An original transfer journal does not have the expected Fixed Assets source.");

        if (journal.ReversesJournalEntryId.HasValue)
            throw new InvalidOperationException(
                "An original transfer journal cannot itself be a reversal journal.");
    }

    private static void ValidateRequest(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        Guid userId,
        ReverseFixedAssetTransferRequest request)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (transferId == Guid.Empty)
            throw new ArgumentException("Transfer ID is required.");

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        if (request.ReversalDate == default)
            throw new ArgumentException("Reversal date is required.");

        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException("Reversal reason is required.");

        if (request.Reason.Trim().Length > 500)
            throw new ArgumentException(
                "Reversal reason cannot exceed 500 characters.");
    }
}

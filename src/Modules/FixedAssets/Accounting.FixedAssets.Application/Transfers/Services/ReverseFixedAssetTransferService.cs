
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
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
    private readonly IJournalEntryRepository _journalRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;

    private readonly CreateJournalEntryService _createJournalService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;

    private readonly IUnitOfWork _unitOfWork;

    public ReverseFixedAssetTransferService(
        IFixedAssetRepository assetRepository,
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IJournalEntryRepository journalRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _transferRepository = transferRepository;
        _auditLogRepository = auditLogRepository;
        _categoryRepository = categoryRepository;
        _depreciationRepository = depreciationRepository;
        _journalRepository = journalRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalService = createJournalService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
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

                if (!transfer.SourceJournalEntryId.HasValue ||
                    !transfer.DestinationJournalEntryId.HasValue)
                {
                    throw new InvalidOperationException(
                        "Both original transfer journal references are required.");
                }

                var asset = await _assetRepository.GetForUpdateAsync(
                    tenantId,
                    transfer.ToCompanyId,
                    transfer.ToAccountingBookId.Value,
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

                var draftDepreciations =
                    await _depreciationRepository.GetDraftsForUpdateAsync(
                        tenantId,
                        asset.Id,
                        ct);

                var draftsToCancel = draftDepreciations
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
                {
                    await _depreciationRepository.SaveChangesAsync(ct);
                }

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

                var sourceJournal =
                    await _journalRepository.GetForUpdateAsync(
                        transfer.SourceJournalEntryId.Value,
                        tenantId,
                        ct);

                var destinationJournal =
                    await _journalRepository.GetForUpdateAsync(
                        transfer.DestinationJournalEntryId.Value,
                        tenantId,
                        ct);

                if (sourceJournal is null || destinationJournal is null)
                    throw new InvalidOperationException(
                        "One or both original transfer journals could not be found.");

                ValidateOriginalJournal(
                    sourceJournal,
                    transfer.FromCompanyId,
                    sourceAccountingBookId);

                ValidateOriginalJournal(
                    destinationJournal,
                    transfer.ToCompanyId,
                    transfer.ToAccountingBookId.Value);

                if (sourceJournal.ReversedByJournalEntryId.HasValue ||
                    destinationJournal.ReversedByJournalEntryId.HasValue)
                {
                    throw new InvalidOperationException(
                        "One or both original transfer journals have already been reversed.");
                }

                var sourceReversalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        sourceAccountingBookId,
                        request.ReversalDate,
                        ct);

                var destinationReversalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        transfer.ToAccountingBookId.Value,
                        request.ReversalDate,
                        ct);

                var sourceReversal = JournalEntry.CreateReversal(
                    sourceJournal,
                    sourceReversalNumber,
                    request.ReversalDate);

                var destinationReversal = JournalEntry.CreateReversal(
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

                // Capture the ownership being reversed for the audit record.
                var previousCompanyId = asset.CompanyId;
                var previousAccountingBookId = asset.AccountingBookId;
                var previousCategoryId = asset.CategoryId;

                asset.TransferOwnership(
                    transfer.FromCompanyId,
                    sourceAccountingBookId,
                    transfer.FromCategoryId.Value,
                    request.ReversalDate);

                transfer.Reverse(
                    sourceReversal.Id,
                    destinationReversal.Id);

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
                    sourceReversalJournalEntryId: sourceReversal.Id,
                    destinationReversalJournalEntryId: destinationReversal.Id);

                await _auditLogRepository.AddAsync(auditLog, ct);

                await _assetRepository.SaveChangesAsync(ct);
                await _transferRepository.SaveChangesAsync(ct);

                return transfer.Id;
            },
            cancellationToken);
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

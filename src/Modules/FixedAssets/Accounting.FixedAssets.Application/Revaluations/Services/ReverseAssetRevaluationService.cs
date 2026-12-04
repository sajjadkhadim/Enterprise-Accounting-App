
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class ReverseAssetRevaluationService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly ReverseJournalEntryService _journalReversalService;
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetDisposalRepository _disposalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReverseAssetRevaluationService(
        IAssetRevaluationRepository revaluationRepository,
        IAssetRevaluationAuditLogRepository auditRepository,
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IJournalNumberGenerator journalNumberGenerator,
        ReverseJournalEntryService journalReversalService,
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetDisposalRepository disposalRepository,
        IUnitOfWork unitOfWork)
    {
        _revaluationRepository = revaluationRepository;
        _auditRepository = auditRepository;
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _journalReversalService = journalReversalService;
        _transferRepository = transferRepository;
        _disposalRepository = disposalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        Guid userId,
        ReverseAssetRevaluationRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(
            tenantId, companyId, accountingBookId,
            revaluationId, userId, request);

        return await _unitOfWork.ExecuteInTransactionAsync(
            ct => ExecuteWithinTransactionAsync(
                tenantId, companyId, accountingBookId,
                revaluationId, userId, request, ct),
            cancellationToken);
    }

    public async Task<Guid> ExecuteWithinTransactionAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        Guid userId,
        ReverseAssetRevaluationRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(
            tenantId, companyId, accountingBookId,
            revaluationId, userId, request);

        var revaluation = await _revaluationRepository.GetForUpdateAsync(
            tenantId, companyId, accountingBookId,
            revaluationId, cancellationToken);

        if (revaluation is null)
            throw new KeyNotFoundException("Asset revaluation was not found.");

        if (revaluation.Status != AssetRevaluationStatus.Posted)
            throw new InvalidOperationException(
                "Only posted asset revaluations can be reversed.");

        if (!revaluation.JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "The revaluation has no associated journal entry.");

        if (revaluation.RevaluationType is not
            (AssetRevaluationType.UpwardRevaluation or
             AssetRevaluationType.DownwardRevaluation))
        {
            throw new InvalidOperationException(
                "Only upward and downward revaluations can currently be reversed.");

        }

        var asset = await _assetRepository.GetForUpdateAsync(
            tenantId, companyId, accountingBookId,
            revaluation.FixedAssetId, cancellationToken);

        if (asset is null)
            throw new KeyNotFoundException("Fixed asset was not found.");

        if (asset.Status != FixedAssetStatus.Active &&
            asset.Status != FixedAssetStatus.FullyDepreciated)
        {
            throw new InvalidOperationException(
                "A revaluation cannot be reversed because the fixed asset is not active or fully depreciated.");
        }


        var hasPostedDepreciation =
            await _depreciationRepository.HasPostedRecordsAfterDateAsync(
                tenantId,
                companyId,
                accountingBookId,
                revaluation.FixedAssetId,
                revaluation.RevaluationDate,
                cancellationToken);

        if (hasPostedDepreciation)
        {
            throw new InvalidOperationException(
                "This revaluation cannot be reversed because depreciation has been posted after its revaluation date. Recalculate or reverse the subsequent depreciation entries first.");
        }

        var hasDraftDepreciation =
            await _depreciationRepository.HasDraftRecordsAfterDateAsync(
                tenantId,
                companyId,
                accountingBookId,
                revaluation.FixedAssetId,
                revaluation.RevaluationDate,
                cancellationToken);

        if (hasDraftDepreciation)
        {
            throw new InvalidOperationException(
                "This revaluation cannot be reversed because draft depreciation records exist after its revaluation date. Cancel or recalculate those depreciation records first.");
        }

        var hasPostedTransfer =
            await _transferRepository.HasPostedTransfersAfterDateAsync(
                tenantId,
                companyId,
                accountingBookId,
                revaluation.FixedAssetId,
                revaluation.RevaluationDate,
                cancellationToken);

        if (hasPostedTransfer)
        {
            throw new InvalidOperationException(
                "This revaluation cannot be reversed because the fixed asset has been transferred after its revaluation date. Reverse the subsequent transfer first.");
        }

        var hasPendingTransfer =
            await _transferRepository.HasPendingTransfersAfterDateAsync(
                tenantId,
                companyId,
                accountingBookId,
                revaluation.FixedAssetId,
                revaluation.RevaluationDate,
                cancellationToken);

        if (hasPendingTransfer)
        {
            throw new InvalidOperationException(
                "This revaluation cannot be reversed because a transfer after its revaluation date is awaiting approval or posting. Complete or cancel the transfer first.");
        }

        var hasPostedDisposal =
            await _disposalRepository.HasPostedDisposalsAfterDateAsync(
                tenantId,
                companyId,
                accountingBookId,
                revaluation.FixedAssetId,
                revaluation.RevaluationDate,
                cancellationToken);

        if (hasPostedDisposal)
        {
            throw new InvalidOperationException(
                "This revaluation cannot be reversed because the fixed asset has been disposed of after its revaluation date.");
        }

        var reversalJournalNumber =
            await _journalNumberGenerator.GenerateNextAsync(
                tenantId,
                accountingBookId,
                request.ReversalDate,
                cancellationToken);

        var reversalJournalId =
            await _journalReversalService.ExecuteWithinTransactionAsync(
                revaluation.JournalEntryId.Value,
                tenantId,
                userId,
                reversalJournalNumber,
                request.ReversalDate,
                cancellationToken);

        var inverseAdjustment = -revaluation.AdjustmentAmount;

        asset.ApplyRevaluation(inverseAdjustment);

        if (revaluation.RevaluationType ==
            AssetRevaluationType.UpwardRevaluation)
        {
            asset.UpdateRevaluationSurplusBalance(inverseAdjustment);
        }

        revaluation.Reverse(reversalJournalId);

        await _auditRepository.AddAsync(
            new AssetRevaluationAuditLog(
                tenantId,
                revaluation.Id,
                AssetRevaluationAuditAction.Reversed,
                userId,
                request.Reason,
                revaluation.PreviousCarryingValue,
                revaluation.NewCarryingValue,
                reversalJournalId),
            cancellationToken);

        await _assetRepository.SaveChangesAsync(cancellationToken);
        await _revaluationRepository.SaveChangesAsync(cancellationToken);

        return reversalJournalId;
    }

    private static void ValidateRequest(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        Guid userId,
        ReverseAssetRevaluationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            revaluationId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Valid tenant, company, accounting book, revaluation and user IDs are required.");
        }

        if (request.ReversalDate == default)
            throw new ArgumentException("A valid reversal date is required.");

        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException("A reversal reason is required.");

        if (request.Reason.Trim().Length > 1000)
            throw new ArgumentException(
                "The reversal reason cannot exceed 1000 characters.");
    }
}

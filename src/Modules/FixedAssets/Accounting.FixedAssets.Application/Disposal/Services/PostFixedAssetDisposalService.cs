
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Disposal.Enums;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class PostFixedAssetDisposalService
{
    private readonly IFixedAssetDisposalRepository _disposalRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IJournalEntryRepository _journalRepository;
    private readonly PostJournalEntryService _postJournalService;
    private readonly RecordFixedAssetBalanceHistoryService _balanceHistoryService;
    private readonly IUnitOfWork _unitOfWork;

    public PostFixedAssetDisposalService(
        IFixedAssetDisposalRepository disposalRepository,
        IFixedAssetRepository assetRepository,
        IJournalEntryRepository journalRepository,
        PostJournalEntryService postJournalService,
        RecordFixedAssetBalanceHistoryService balanceHistoryService,
        IUnitOfWork unitOfWork)
    {
        _disposalRepository = disposalRepository;
        _assetRepository = assetRepository;
        _journalRepository = journalRepository;
        _postJournalService = postJournalService;
        _balanceHistoryService = balanceHistoryService;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetDisposalResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid disposalId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var disposal = await _disposalRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                disposalId,
                ct);

            if (disposal is null)
                throw new InvalidOperationException("Disposal was not found.");

            if (disposal.Status != AssetDisposalStatus.Approved)
                throw new InvalidOperationException(
                    "Only approved disposals can be posted.");

            if (disposal.PostedAtUtc.HasValue ||
                !disposal.JournalEntryId.HasValue)
            {
                throw new InvalidOperationException(
                    "The disposal must have an unposted journal before posting.");
            }

            var asset = await _assetRepository.GetForUpdateAsync(
                tenantId,
                companyId,
                accountingBookId,
                disposal.FixedAssetId,
                ct);

            if (asset is null)
                throw new InvalidOperationException("Fixed asset was not found.");

            if (asset.Status != FixedAssetStatus.Active &&
                asset.Status != FixedAssetStatus.FullyDepreciated)
            {
                throw new InvalidOperationException(
                    "Only active or fully depreciated assets can be disposed.");
            }

            var journal = await _journalRepository.GetByIdAsync(
                tenantId,
                disposal.JournalEntryId.Value,
                ct);

            if (journal is null)
                throw new InvalidOperationException(
                    "Disposal journal entry was not found.");

            if (journal.Status != JournalStatus.Approved)
                throw new InvalidOperationException(
                    "The disposal journal must be approved before posting.");

            await _postJournalService.ExecuteWithinTransactionAsync(
                journal.Id,
                tenantId,
                userId,
                ct);

            if (disposal.DisposalScope == AssetDisposalScope.Partial)
            {
                asset.RecordPartialDisposal(
                    disposal.OriginalCost,
                    disposal.AccumulatedDepreciation,
                    disposal.AccumulatedImpairment,
                    disposal.RevaluationAdjustment);
            }
            else
            {
                if (disposal.DisposalMethod == AssetDisposalMethod.WriteOff)
                    asset.WriteOff();
                else
                    asset.Dispose();
            }

            disposal.Post(journal.Id);

            await _balanceHistoryService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                asset.Id,
                disposal.DisposalDate,
                "Disposal",
                journal.Id,
                ct);

            await _disposalRepository.SaveChangesAsync(ct);

            return new FixedAssetDisposalResponse(
                disposal.Id,
                disposal.FixedAssetId,
                disposal.DisposalMethod,
                disposal.DisposalScope,
                disposal.DisposalPercentage,
                disposal.DisposalDate,
                disposal.OriginalCost,
                disposal.AccumulatedDepreciation,
                disposal.AccumulatedImpairment,
                disposal.RevaluationAdjustment,
                disposal.NetBookValue,
                disposal.DisposalProceeds,
                disposal.DisposalCosts,
                disposal.GainOrLoss,
                disposal.CurrencyCode,
                disposal.Description,
                disposal.JournalEntryId,
                disposal.Status,
                disposal.RejectionReason,
                disposal.CreatedAtUtc,
                disposal.SubmittedAtUtc,
                disposal.ApprovedAtUtc,
                disposal.RejectedAtUtc,
                disposal.PostedAtUtc);
        }, cancellationToken);
    }
}

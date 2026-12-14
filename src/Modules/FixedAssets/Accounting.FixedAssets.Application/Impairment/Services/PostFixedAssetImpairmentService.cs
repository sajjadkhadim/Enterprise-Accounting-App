
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Impairment.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Impairment.Enums;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class PostFixedAssetImpairmentService
{
    private readonly IFixedAssetImpairmentRepository _impairmentRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IHypotheticalCarryingAmountService _hypotheticalService;
    private readonly PostJournalEntryService _postJournalService;
    private readonly RecordFixedAssetImpairmentHistoryService _historyService;
    private readonly IUnitOfWork _unitOfWork;

    public PostFixedAssetImpairmentService(
        IFixedAssetImpairmentRepository impairmentRepository,
        IFixedAssetRepository assetRepository,
        IHypotheticalCarryingAmountService hypotheticalService,
        PostJournalEntryService postJournalService,
        RecordFixedAssetImpairmentHistoryService historyService,
        IUnitOfWork unitOfWork)
    {
        _impairmentRepository = impairmentRepository;
        _assetRepository = assetRepository;
        _hypotheticalService = hypotheticalService;
        _postJournalService = postJournalService;
        _historyService = historyService;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid impairmentId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            impairmentId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, impairment and user IDs are required.");
        }

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var impairment = await _impairmentRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                impairmentId,
                ct);

            if (impairment is null)
                throw new KeyNotFoundException(
                    "Impairment assessment was not found.");

            if (impairment.Status != AssetImpairmentStatus.Approved)
                throw new InvalidOperationException(
                    "Only approved impairment assessments can be posted.");

            if (!impairment.JournalEntryId.HasValue)
                throw new InvalidOperationException(
                    "The impairment assessment has no associated journal entry.");

            var journalEntryId = impairment.JournalEntryId.Value;

            var asset = await _assetRepository.GetForUpdateAsync(
                tenantId,
                companyId,
                accountingBookId,
                impairment.FixedAssetId,
                ct);

            if (asset is null)
                throw new KeyNotFoundException("Fixed asset was not found.");

            const decimal tolerance = 0.01m;

            if (Math.Abs(
                    asset.NetBookValue - impairment.CarryingAmountBefore)
                > tolerance)
            {
                throw new InvalidOperationException(
                    "The asset carrying amount has changed since the impairment assessment. Reassess the impairment before posting.");
            }

            if (impairment.ImpairmentType == AssetImpairmentType.Initial)
            {
                if (impairment.ImpairmentAmount <= 0)
                    throw new InvalidOperationException(
                        "The impairment amount must be greater than zero.");

                asset.RecordImpairment(impairment.ImpairmentAmount);
            }
            else if (impairment.ImpairmentType == AssetImpairmentType.Reversal)
            {
                var hypothetical = await _hypotheticalService.CalculateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    impairment.AssessmentDate,
                    ct);

                if (!hypothetical.HistoricalDataComplete)
                    throw new InvalidOperationException(
                        "Historical data is incomplete. The impairment reversal cannot be posted.");

                var postedImpairments =
                    await _impairmentRepository.GetPostedByAssetAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        asset.Id,
                        ct);

                // Only impairment movements posted on or before the
                // assessment date are included in the reversal ceiling.
                var historicalImpairments = postedImpairments
                    .Where(x =>
                        x.PostedAtUtc.HasValue &&
                        DateOnly.FromDateTime(x.PostedAtUtc.Value)
                            <= impairment.AssessmentDate)
                    .ToList();

                var recognizedImpairment = historicalImpairments
                    .Where(x =>
                        x.ImpairmentType == AssetImpairmentType.Initial)
                    .Sum(x => x.ImpairmentAmount);

                var previouslyReversed = historicalImpairments
                    .Where(x =>
                        x.ImpairmentType == AssetImpairmentType.Reversal)
                    .Sum(x => x.ImpairmentAmount);

                var outstandingImpairment = Math.Max(
                    0m,
                    recognizedImpairment - previouslyReversed);

                var hypotheticalCeiling = Math.Max(
                    0m,
                    hypothetical.HypotheticalCarryingAmount -
                    asset.NetBookValue);

                var recoverableAmountCeiling = Math.Max(
                    0m,
                    impairment.RecoverableAmount -
                    asset.NetBookValue);

                var maximumPermittedReversal = Math.Min(
                    outstandingImpairment,
                    Math.Min(
                        hypotheticalCeiling,
                        recoverableAmountCeiling));

                maximumPermittedReversal = decimal.Round(
                    maximumPermittedReversal,
                    2,
                    MidpointRounding.AwayFromZero);

                if (impairment.ImpairmentAmount <= 0 ||
                    impairment.ImpairmentAmount >
                    maximumPermittedReversal)
                {
                    throw new InvalidOperationException(
                        $"The requested reversal exceeds the IAS 36 limit. Maximum permitted reversal: {maximumPermittedReversal:N2}.");
                }

                asset.ReverseImpairment(
                    impairment.ImpairmentAmount,
                    maximumPermittedReversal);
            }
            else
            {
                throw new InvalidOperationException(
                    "Unsupported impairment type.");
            }

            await _postJournalService.ExecuteWithinTransactionAsync(
                journalEntryId,
                tenantId,
                userId,
                ct);

            impairment.Post(journalEntryId);

            await _assetRepository.SaveChangesAsync(ct);
            await _impairmentRepository.SaveChangesAsync(ct);

            await _historyService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                impairment.Id,
                AssetImpairmentStatus.Posted,
                "Posted",
                userId,
                $"Journal entry: {journalEntryId}",
                ct);
            return true;
        }, cancellationToken);
    }
}

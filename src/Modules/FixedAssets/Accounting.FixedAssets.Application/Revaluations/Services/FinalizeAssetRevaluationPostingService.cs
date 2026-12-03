
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class FinalizeAssetRevaluationPostingService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly PostJournalEntryService _postJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public FinalizeAssetRevaluationPostingService(
        IAssetRevaluationRepository revaluationRepository,
        IAssetRevaluationAuditLogRepository auditRepository,
        IFixedAssetRepository assetRepository,
        PostJournalEntryService postJournalService,
        IUnitOfWork unitOfWork)
    {
        _revaluationRepository = revaluationRepository;
        _auditRepository = auditRepository;
        _assetRepository = assetRepository;
        _postJournalService = postJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            revaluationId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var revaluation =
                    await _revaluationRepository.GetForUpdateAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        revaluationId,
                        ct)
                    ?? throw new InvalidOperationException(
                        "Asset revaluation was not found.");

                if (revaluation.Status != AssetRevaluationStatus.Approved)
                {
                    throw new InvalidOperationException(
                        "Only approved asset revaluations can be posted.");
                }

                if (!revaluation.JournalEntryId.HasValue ||
                    revaluation.JournalEntryId.Value == Guid.Empty)
                {
                    throw new InvalidOperationException(
                        "The revaluation does not have an associated journal entry.");
                }

                var journalEntryId = revaluation.JournalEntryId.Value;

                var asset =
                    await _assetRepository.GetForUpdateAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        revaluation.FixedAssetId,
                        ct)
                    ?? throw new InvalidOperationException(
                        "Fixed asset was not found.");

                if (asset.NetBookValue != revaluation.PreviousCarryingValue)
                {
                    throw new InvalidOperationException(
                        "The asset carrying value has changed since this revaluation was created.");
                }

                if (revaluation.RevaluationType ==
                    AssetRevaluationType.ImpairmentReversal)
                {
                    throw new InvalidOperationException(
                        "Impairment reversals are not yet enabled. The historical carrying-value ceiling must be implemented first.");
                }

                // Until the journal creation workflow supports allocating
                // reductions against an existing revaluation surplus,
                // prevent posting that would produce incorrect accounting.
                if (revaluation.RevaluationType is
                        AssetRevaluationType.DownwardRevaluation or
                        AssetRevaluationType.Impairment &&
                    asset.RevaluationSurplusBalance > 0)
                {
                    throw new InvalidOperationException(
                        "This asset has an existing revaluation surplus. The reduction must first be allocated against that surplus before posting.");
                }

                // This also validates that the associated journal is approved,
                // the fiscal period is open, and all posting accounts remain valid.
                await _postJournalService.ExecuteWithinTransactionAsync(
                    journalEntryId,
                    tenantId,
                    userId,
                    ct);

                switch (revaluation.RevaluationType)
                {
                    case AssetRevaluationType.UpwardRevaluation:
                        asset.ApplyRevaluation(
                            revaluation.AdjustmentAmount);

                        asset.UpdateRevaluationSurplusBalance(
                            revaluation.AdjustmentAmount);
                        break;

                    case AssetRevaluationType.DownwardRevaluation:
                        asset.ApplyRevaluation(
                            revaluation.AdjustmentAmount);
                        break;

                    case AssetRevaluationType.Impairment:
                        asset.RecordImpairment(
                            Math.Abs(revaluation.AdjustmentAmount));
                        break;

                    default:
                        throw new InvalidOperationException(
                            "Unsupported asset revaluation type.");
                }

                revaluation.Post(journalEntryId);

                var auditLog = new AssetRevaluationAuditLog(
                    tenantId,
                    revaluation.Id,
                    AssetRevaluationAuditAction.Posted,
                    userId,
                    revaluation.Reason,
                    revaluation.PreviousCarryingValue,
                    revaluation.NewCarryingValue,
                    journalEntryId);

                await _auditRepository.AddAsync(auditLog, ct);

                await _assetRepository.SaveChangesAsync(ct);
                await _revaluationRepository.SaveChangesAsync(ct);

                return journalEntryId;
            },
            cancellationToken);
    }
}

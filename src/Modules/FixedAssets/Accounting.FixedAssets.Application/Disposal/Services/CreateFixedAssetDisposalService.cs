
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Disposal.Entities;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class CreateFixedAssetDisposalService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDisposalRepository _disposalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFixedAssetDisposalService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDisposalRepository disposalRepository,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _disposalRepository = disposalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetDisposalResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CreateFixedAssetDisposalRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var asset = await _assetRepository.GetForUpdateAsync(
                tenantId,
                companyId,
                accountingBookId,
                request.FixedAssetId,
                ct);

            if (asset is null)
                throw new InvalidOperationException("Fixed asset was not found.");

            if (asset.Status != FixedAssetStatus.Active &&
                asset.Status != FixedAssetStatus.FullyDepreciated)
            {
                throw new InvalidOperationException(
                    "Only active or fully depreciated assets can be disposed.");
            }

            var hasOutstandingDisposal =
                await _disposalRepository.HasOutstandingDisposalAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    ct);

            if (hasOutstandingDisposal)
            {
                throw new InvalidOperationException(
                    "This asset already has a disposal awaiting completion. " +
                    "Complete, reject, or cancel it before creating another disposal.");
            }

            var disposal = new FixedAssetDisposal(
                tenantId,
                companyId,
                accountingBookId,
                asset.Id,
                request.DisposalMethod,
                request.DisposalScope,
                request.DisposalPercentage,
                request.DisposalDate,
                asset.AcquisitionCost,
                asset.AccumulatedDepreciation,
                asset.AccumulatedImpairment,
                asset.RevaluationAdjustment,
                request.DisposalProceeds,
                request.DisposalCosts,
                asset.CurrencyCode,
                request.Description);

            await _disposalRepository.AddAsync(disposal, ct);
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

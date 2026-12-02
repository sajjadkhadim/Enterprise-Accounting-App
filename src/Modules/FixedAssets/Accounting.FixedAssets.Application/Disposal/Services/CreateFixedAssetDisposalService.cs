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

    public CreateFixedAssetDisposalService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDisposalRepository disposalRepository)
    {
        _assetRepository = assetRepository;
        _disposalRepository = disposalRepository;
    }

    public async Task<FixedAssetDisposalResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CreateFixedAssetDisposalRequest request,
        CancellationToken cancellationToken = default)
    {
        var asset = await _assetRepository.GetForUpdateAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.FixedAssetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException(
                "Fixed asset was not found.");

        if (asset.Status != FixedAssetStatus.Active &&
            asset.Status != FixedAssetStatus.FullyDepreciated)
            throw new InvalidOperationException(
                "Only active or fully depreciated assets can be disposed.");

        var disposal = new FixedAssetDisposal(
            tenantId,
            companyId,
            accountingBookId,
            asset.Id,
            request.DisposalMethod,
            request.DisposalDate,
            asset.AcquisitionCost,
            asset.AccumulatedDepreciation,
            request.DisposalProceeds,
            asset.CurrencyCode,
            request.Description);

        await _disposalRepository.AddAsync(
            disposal,
            cancellationToken);

        await _disposalRepository.SaveChangesAsync(
            cancellationToken);

        return new FixedAssetDisposalResponse(
            disposal.Id,
            disposal.FixedAssetId,
            disposal.DisposalMethod,
            disposal.DisposalDate,
            disposal.OriginalCost,
            disposal.AccumulatedDepreciation,
            disposal.NetBookValue,
            disposal.DisposalProceeds,
            disposal.GainOrLoss,
            disposal.CurrencyCode,
            disposal.Description,
            disposal.JournalEntryId,
            disposal.CreatedAtUtc,
            disposal.PostedAtUtc);
    }
}

using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Domain.Assets.Interfaces;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class CapitalizeFixedAssetService
{
    private readonly IFixedAssetRepository _repository;

    public CapitalizeFixedAssetService(IFixedAssetRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly capitalizationDate,
        CancellationToken cancellationToken = default)
    {
        var asset = await _repository.GetForUpdateAsync(
            tenantId,
            companyId,
            accountingBookId,
            assetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException(
                "Fixed asset was not found.");

        asset.Capitalize(capitalizationDate);

        await _repository.SaveChangesAsync(cancellationToken);

        return new FixedAssetResponse(
            asset.Id,
            asset.CategoryId,
            asset.AssetCode,
            asset.Name,
            asset.Description,
            asset.SerialNumber,
            asset.AcquisitionType,
            asset.AcquisitionDate,
            asset.CapitalizationDate!.Value,
            asset.AcquisitionCost,
            asset.ResidualValue,
            asset.AccumulatedDepreciation,
            asset.NetBookValue,
            asset.CurrencyCode,
            asset.DepreciationMethod,
            asset.DepreciationFrequency,
            asset.UsefulLifeMonths,
            asset.EstimatedTotalUnits,
            asset.ProductionUnitOfMeasure,
            asset.Status,
            asset.CreatedAtUtc,
            asset.UpdatedAtUtc ?? asset.CreatedAtUtc);
    }
}

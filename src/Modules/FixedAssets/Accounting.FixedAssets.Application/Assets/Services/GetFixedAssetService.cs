
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Domain.Assets.Interfaces;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class GetFixedAssetService
{
    private readonly IFixedAssetRepository _repository;

    public GetFixedAssetService(IFixedAssetRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        CancellationToken cancellationToken = default)
    {
        var asset = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            assetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException(
                "Fixed asset was not found.");

        return new FixedAssetResponse(
            asset.Id,
            asset.CategoryId,
            asset.AssetCode,
            asset.Name,
            asset.Description,
            asset.SerialNumber,
            asset.AcquisitionType,
            asset.AcquisitionDate,
            asset.CapitalizationDate ?? asset.AcquisitionDate,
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
            asset.UpdatedAtUtc ?? asset.CreatedAtUtc,
            asset.AcquisitionJournalEntryId,
            asset.AccumulatedImpairment,
            asset.RevaluationAdjustment,
            asset.RevaluationSurplusBalance,
            asset.DepreciableAmount);
    }
}

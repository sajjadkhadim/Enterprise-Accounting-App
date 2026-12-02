using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class CreateFixedAssetService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;

    public CreateFixedAssetService(
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository)
    {
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<FixedAssetResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CreateFixedAssetRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var category = await _categoryRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.CategoryId,
            cancellationToken);

        if (category is null)
            throw new InvalidOperationException(
                "The specified fixed asset category was not found.");

        if (!category.IsActive)
            throw new InvalidOperationException(
                "The specified fixed asset category is inactive.");

        var asset = new FixedAsset(
            tenantId,
            companyId,
            accountingBookId,
            request.CategoryId,
            request.AssetCode,
            request.Name,
            request.AcquisitionType,
            request.AcquisitionDate,
            request.AcquisitionCost,
            request.ResidualValue,
            request.CurrencyCode,
            request.DepreciationMethod,
            request.DepreciationFrequency,
            request.UsefulLifeMonths,
            request.Description,
            request.SerialNumber);

        asset.Capitalize(request.CapitalizationDate);

        await _assetRepository.AddAsync(
            asset,
            cancellationToken);

        await _assetRepository.SaveChangesAsync(
            cancellationToken);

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
            asset.Status,
            asset.CreatedAtUtc,
            asset.UpdatedAtUtc ?? asset.CreatedAtUtc);
    }
}
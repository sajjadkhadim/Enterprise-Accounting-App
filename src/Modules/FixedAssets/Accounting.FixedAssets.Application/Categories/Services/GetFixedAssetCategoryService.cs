using Accounting.FixedAssets.Application.Categories.DTOs;
using Accounting.FixedAssets.Domain.Categories.Interfaces;

namespace Accounting.FixedAssets.Application.Categories.Services;

public sealed class GetFixedAssetCategoryService
{
    private readonly IFixedAssetCategoryRepository _repository;

    public GetFixedAssetCategoryService(
        IFixedAssetCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetCategoryResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            categoryId,
            cancellationToken);

        if (category is null)
            throw new InvalidOperationException(
                "Fixed asset category was not found.");

        return new FixedAssetCategoryResponse(
            category.Id,
            category.Code,
            category.Name,
            category.Description,
            category.AssetAccountId,
            category.ConstructionInProgressAccountId,
            category.AccumulatedDepreciationAccountId,
            category.DepreciationExpenseAccountId,
            category.DefaultDepreciationMethod,
            category.DefaultUsefulLifeMonths,
            category.DefaultResidualValuePercentage,
             category.MeasurementModel,
            category.IsActive,
            category.CreatedAtUtc,
            category.UpdatedAtUtc ?? category.CreatedAtUtc);
    }
}
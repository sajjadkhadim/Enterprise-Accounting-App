using Accounting.FixedAssets.Application.Categories.DTOs;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.FixedAssets.Domain.Categories.Interfaces;

namespace Accounting.FixedAssets.Application.Categories.Services;

public sealed class CreateFixedAssetCategoryService
{
    private readonly IFixedAssetCategoryRepository _repository;

    public CreateFixedAssetCategoryService(
        IFixedAssetCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetCategoryResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CreateFixedAssetCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var category = new FixedAssetCategory(
            tenantId,
            companyId,
            accountingBookId,
            request.Code,
            request.Name,
            request.AssetAccountId,
            request.AccumulatedDepreciationAccountId,
            request.DepreciationExpenseAccountId,
            request.DefaultDepreciationMethod,
            request.DefaultUsefulLifeMonths,
            request.DefaultResidualValuePercentage,
            request.Description);

        await _repository.AddAsync(category, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return new FixedAssetCategoryResponse(
            category.Id,
            category.Code,
            category.Name,
            category.Description,
            category.AssetAccountId,
            category.AccumulatedDepreciationAccountId,
            category.DepreciationExpenseAccountId,
            category.DefaultDepreciationMethod,
            category.DefaultUsefulLifeMonths,
            category.DefaultResidualValuePercentage,
            category.IsActive,
            category.CreatedAtUtc,
            category.UpdatedAtUtc ?? category.CreatedAtUtc);
    }
}
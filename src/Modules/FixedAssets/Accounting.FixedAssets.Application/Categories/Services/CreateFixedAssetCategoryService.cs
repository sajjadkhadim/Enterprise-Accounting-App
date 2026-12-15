
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Categories.DTOs;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.FixedAssets.Domain.Categories.Interfaces;

namespace Accounting.FixedAssets.Application.Categories.Services;

public sealed class CreateFixedAssetCategoryService
{
    private readonly IFixedAssetCategoryRepository _repository;
    private readonly IFixedAssetCategoryMeasurementHistoryRepository _measurementHistoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFixedAssetCategoryService(
        IFixedAssetCategoryRepository repository,
        IFixedAssetCategoryMeasurementHistoryRepository measurementHistoryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _measurementHistoryRepository = measurementHistoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetCategoryResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CreateFixedAssetCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var category = new FixedAssetCategory(
                tenantId,
                companyId,
                accountingBookId,
                request.Code,
                request.Name,
                request.AssetAccountId,
                request.ConstructionInProgressAccountId,
                request.AccumulatedDepreciationAccountId,
                request.DepreciationExpenseAccountId,
                request.DefaultDepreciationMethod,
                request.DefaultUsefulLifeMonths,
                request.DefaultResidualValuePercentage,
                request.Description,
                request.MeasurementModel);

            var measurementHistory =
                new FixedAssetCategoryMeasurementHistory(
                    tenantId,
                    companyId,
                    accountingBookId,
                    category.Id,
                    category.MeasurementModel,
                    DateOnly.FromDateTime(DateTime.UtcNow));

            await _repository.AddAsync(category, ct);

            await _measurementHistoryRepository.AddAsync(
                measurementHistory,
                ct);

            await _repository.SaveChangesAsync(ct);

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
        }, cancellationToken);
    }
}

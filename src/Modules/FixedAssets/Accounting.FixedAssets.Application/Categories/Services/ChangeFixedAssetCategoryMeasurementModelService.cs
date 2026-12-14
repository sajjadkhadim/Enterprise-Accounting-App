
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Categories.DTOs;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.FixedAssets.Application.Categories.Services;

public sealed class ChangeFixedAssetCategoryMeasurementModelService
{
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetCategoryMeasurementHistoryRepository _historyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ChangeFixedAssetCategoryMeasurementModelService(
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetCategoryMeasurementHistoryRepository historyRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _categoryRepository = categoryRepository;
        _historyRepository = historyRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task ExecuteAsync(
        Guid accountingBookId,
        Guid categoryId,
        ChangeFixedAssetCategoryMeasurementModelRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "A tenant and company must be selected.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (accountingBookId == Guid.Empty || categoryId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book ID and category ID are required.");

        if (!Enum.IsDefined(request.MeasurementModel))
            throw new ArgumentOutOfRangeException(
                nameof(request.MeasurementModel));

        if (request.EffectiveFromDate == DateOnly.MinValue)
            throw new ArgumentOutOfRangeException(
                nameof(request.EffectiveFromDate));

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var category = await _categoryRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                categoryId,
                ct);

            if (category is null)
                throw new KeyNotFoundException(
                    "Fixed asset category was not found.");

            var currentHistory =
                await _historyRepository.GetCurrentForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    categoryId,
                    ct);

            if (currentHistory is null)
                throw new InvalidOperationException(
                    "The category has no current measurement-model history.");

            if (request.EffectiveFromDate <= currentHistory.EffectiveFromDate)
                throw new InvalidOperationException(
                    "The new effective date must be later than the current measurement-model effective date.");

            if (request.MeasurementModel == category.MeasurementModel)
                throw new InvalidOperationException(
                    "The requested measurement model is already active.");

            currentHistory.Close(request.EffectiveFromDate.AddDays(-1));

            var newHistory =
                new Accounting.FixedAssets.Domain.Categories.Entities.FixedAssetCategoryMeasurementHistory(
                    tenantId,
                    companyId,
                    accountingBookId,
                    categoryId,
                    request.MeasurementModel,
                    request.EffectiveFromDate);

            category.ChangeMeasurementModel(request.MeasurementModel);

            await _historyRepository.AddAsync(newHistory, ct);

            await _categoryRepository.SaveChangesAsync(ct);
            return category;
        }, cancellationToken);
    }
}

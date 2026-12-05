using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Interfaces;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class GetFixedAssetDepreciationForecastService
{
    private readonly IFixedAssetDepreciationForecastRepository _repository;

    public GetFixedAssetDepreciationForecastService(
        IFixedAssetDepreciationForecastRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetDepreciationForecastResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetDepreciationForecastQuery query,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company and accounting book are required.");
        }

        if (query.StartDate == default ||
            query.EndDate == default ||
            query.EndDate < query.StartDate)
        {
            throw new ArgumentException(
                "A valid forecast date range is required.");
        }

        if (query.StartDate.Day != 1)
        {
            throw new ArgumentException(
                "The forecast start date must be the first day of a calendar month.");
        }

        if (query.EndDate !=
            new DateOnly(
                query.EndDate.Year,
                query.EndDate.Month,
                DateTime.DaysInMonth(
                    query.EndDate.Year,
                    query.EndDate.Month)))
        {
            throw new ArgumentException(
                "The forecast end date must be the last day of a calendar month.");
        }

        if (query.CategoryId == Guid.Empty ||
            query.FixedAssetId == Guid.Empty)
        {
            throw new ArgumentException(
                "Category and fixed asset identifiers must be valid when provided.");
        }

        return await _repository.GetForecastAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);
    }
}
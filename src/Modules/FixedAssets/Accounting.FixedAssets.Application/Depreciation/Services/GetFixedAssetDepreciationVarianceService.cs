
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class GetFixedAssetDepreciationVarianceService
{
    private readonly IFixedAssetDepreciationVarianceRepository _repository;

    public GetFixedAssetDepreciationVarianceService(
        IFixedAssetDepreciationVarianceRepository repository)
    {
        _repository = repository;
    }

    public Task<FixedAssetDepreciationVarianceReportResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetDepreciationVarianceQuery query,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        ArgumentNullException.ThrowIfNull(query);

        if (query.PeriodStartDate == default ||
            query.PeriodEndDate == default ||
            query.PeriodEndDate < query.PeriodStartDate)
        {
            throw new ArgumentException("A valid reporting period is required.");
        }

        if (query.CategoryId == Guid.Empty ||
            query.FixedAssetId == Guid.Empty)
        {
            throw new ArgumentException("Optional filter IDs cannot be empty.");
        }

        return _repository.GetVarianceReportAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);
    }
}

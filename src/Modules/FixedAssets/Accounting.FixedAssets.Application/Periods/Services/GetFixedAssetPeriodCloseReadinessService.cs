using Accounting.FixedAssets.Application.Periods.DTOs;
using Accounting.FixedAssets.Application.Periods.Interfaces;

namespace Accounting.FixedAssets.Application.Periods.Services;

public sealed class GetFixedAssetPeriodCloseReadinessService
{
    private readonly IFixedAssetPeriodCloseRepository _repository;

    public GetFixedAssetPeriodCloseReadinessService(
        IFixedAssetPeriodCloseRepository repository)
    {
        _repository = repository;
    }

    public Task<FixedAssetPeriodCloseReadinessResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetPeriodCloseReadinessQuery query,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        ArgumentNullException.ThrowIfNull(query);

        if (query.PeriodStartDate > query.PeriodEndDate)
            throw new ArgumentException(
                "Period start date cannot be after period end date.");

        return _repository.GetReadinessAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);
    }
}
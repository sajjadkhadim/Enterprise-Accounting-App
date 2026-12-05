using Accounting.FixedAssets.Application.Periods.DTOs;

namespace Accounting.FixedAssets.Application.Periods.Interfaces;

public interface IFixedAssetPeriodCloseRepository
{
    Task<FixedAssetPeriodCloseReadinessResponse> GetReadinessAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetPeriodCloseReadinessQuery query,
        CancellationToken cancellationToken = default);
}
using Accounting.FixedAssets.Application.Budgets.DTOs;

namespace Accounting.FixedAssets.Application.Budgets.Interfaces;

public interface IFixedAssetDepreciationForecastRepository
{
    Task<FixedAssetDepreciationForecastResponse> GetForecastAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetDepreciationForecastQuery query,
        CancellationToken cancellationToken = default);
}
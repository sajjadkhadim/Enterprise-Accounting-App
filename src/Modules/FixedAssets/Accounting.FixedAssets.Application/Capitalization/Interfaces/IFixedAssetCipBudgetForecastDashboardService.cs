using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetForecastDashboardService
{
    Task<FixedAssetCipBudgetForecastDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);
}
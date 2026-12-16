using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetForecastRiskDashboardService
{
    Task<FixedAssetCipBudgetForecastRiskDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);
}
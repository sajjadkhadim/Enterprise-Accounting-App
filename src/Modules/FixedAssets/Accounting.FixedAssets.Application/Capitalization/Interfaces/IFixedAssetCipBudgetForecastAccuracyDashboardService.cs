using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetForecastAccuracyDashboardService
{
    Task<FixedAssetCipBudgetForecastAccuracyDashboardResponse>
        GetDashboardAsync(
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default);
}
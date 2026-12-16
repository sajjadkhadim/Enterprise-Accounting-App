using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetAlertNotificationDashboardService
{
    Task<FixedAssetCipBudgetAlertNotificationDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);
}
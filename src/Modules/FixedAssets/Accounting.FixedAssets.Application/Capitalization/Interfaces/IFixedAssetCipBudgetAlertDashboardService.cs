using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetAlertDashboardService
{
    Task<FixedAssetCipBudgetAlertDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);
}
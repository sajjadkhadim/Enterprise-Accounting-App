using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetAlertNotificationHistoryService
{
    Task<FixedAssetCipBudgetAlertNotificationHistoryResponse> GetHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid alertId,
        CancellationToken cancellationToken = default);
}
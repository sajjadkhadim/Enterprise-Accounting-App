
using Accounting.FixedAssets.Application.Maintenance.DTOs;

namespace Accounting.FixedAssets.Application.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceNotificationSettingsService
{
    Task<MaintenanceNotificationSettingsDto?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<MaintenanceNotificationSettingsDto> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        UpdateMaintenanceNotificationSettingsRequest request,
        CancellationToken cancellationToken = default);
}

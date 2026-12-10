
using Accounting.FixedAssets.Domain.Maintenance.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceNotificationSettingsRepository
{
    Task<FixedAssetMaintenanceNotificationSettings?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceNotificationSettings>> GetAllEnabledAsync(
        CancellationToken cancellationToken = default);
        
    Task AddAsync(
        FixedAssetMaintenanceNotificationSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

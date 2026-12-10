
using Accounting.FixedAssets.Application.Maintenance.DTOs;

namespace Accounting.FixedAssets.Application.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceNotificationRecipientService
{
    Task<IReadOnlyList<MaintenanceNotificationRecipientDto>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<MaintenanceNotificationRecipientDto> AddAsync(
        Guid tenantId,
        Guid companyId,
        AddMaintenanceNotificationRecipientRequest request,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid recipientId,
        UpdateMaintenanceNotificationRecipientRequest request,
        CancellationToken cancellationToken = default);
}

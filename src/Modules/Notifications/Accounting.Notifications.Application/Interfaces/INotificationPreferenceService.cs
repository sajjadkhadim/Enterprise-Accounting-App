using Accounting.Notifications.Application.DTOs;

namespace Accounting.Notifications.Application.Interfaces;

public interface INotificationPreferenceService
{
    Task UpdateAsync(
        Guid tenantId,
        Guid userId,
        UpdateNotificationPreferenceRequest request,
        CancellationToken cancellationToken = default);
}
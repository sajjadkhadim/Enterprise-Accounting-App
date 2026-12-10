using Accounting.Notifications.Domain.Entities;
using Accounting.Notifications.Domain.Enums;

namespace Accounting.Notifications.Domain.Interfaces;

public interface INotificationPreferenceRepository
{
    Task<NotificationPreference?> GetAsync(
        Guid tenantId,
        Guid userId,
        NotificationType type,
        NotificationChannel channel,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        NotificationPreference preference,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
using Accounting.Notifications.Domain.Entities;

namespace Accounting.Notifications.Domain.Interfaces;

public interface INotificationRepository
{
    Task<Notification?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid notificationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        bool unreadOnly,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Notification>> GetPendingAsync(
        DateTime asOfUtc,
        int take,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByDeduplicationKeyAsync(
        Guid tenantId,
        string deduplicationKey,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Notification>> GetByReferenceAsync(
        Guid tenantId,
        Guid companyId,
        string referenceType,
        Guid referenceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Notification>> GetByReferenceTypeAsync(
        Guid tenantId,
        Guid companyId,
        string referenceType,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Notification notification,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
using Accounting.Notifications.Application.DTOs;

namespace Accounting.Notifications.Application.Interfaces;

public interface INotificationService
{
    Task<Guid> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateNotificationRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationDto>> GetUserNotificationsAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        bool unreadOnly,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task MarkAsReadAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid notificationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationDto>> GetByReferenceAsync(
        Guid tenantId,
        Guid companyId,
        string referenceType,
        Guid referenceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationDto>> GetByReferenceTypeAsync(
        Guid tenantId,
        Guid companyId,
        string referenceType,
        CancellationToken cancellationToken = default);

}
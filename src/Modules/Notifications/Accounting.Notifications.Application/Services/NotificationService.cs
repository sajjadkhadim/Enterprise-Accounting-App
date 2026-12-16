
using Accounting.Application.Abstractions;
using Accounting.Notifications.Application.DTOs;
using Accounting.Notifications.Application.Exceptions;
using Accounting.Notifications.Application.Interfaces;
using Accounting.Notifications.Domain.Entities;
using Accounting.Notifications.Domain.Enums;
using Accounting.Notifications.Domain.Interfaces;

namespace Accounting.Notifications.Application.Services;

public sealed class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateNotificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Channel == NotificationChannel.Email
            || request.Channel == NotificationChannel.Sms
            || request.Channel == NotificationChannel.Push)
        {
            throw new NotSupportedException(
                $"The {request.Channel} notification channel is not configured yet.");
        }

        var notification = new Notification(
            tenantId,
            companyId,
            request.RecipientUserId,
            request.Type,
            request.Channel,
            request.Title,
            request.Message,
            request.ReferenceType,
            request.ReferenceId,
            request.DeduplicationKey,
            request.ScheduledAtUtc);

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            if (!string.IsNullOrWhiteSpace(request.DeduplicationKey)
                && await _notificationRepository.ExistsByDeduplicationKeyAsync(
                    tenantId,
                    request.DeduplicationKey,
                    ct))
            {
                throw new DuplicateNotificationException(
                    "A notification with this deduplication key already exists.");
            }

            await _notificationRepository.AddAsync(notification, ct);

            if (request.Channel == NotificationChannel.InApp
                && (request.ScheduledAtUtc == null
                    || request.ScheduledAtUtc <= DateTime.UtcNow))
            {
                notification.MarkAsProcessing();
                notification.MarkAsSent();
            }

            await _notificationRepository.SaveChangesAsync(ct);
            return notification.Id;
        }, cancellationToken);

        return notification.Id;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetUserNotificationsAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        bool unreadOnly,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var notifications =
            await _notificationRepository.GetUserNotificationsAsync(
                tenantId,
                companyId,
                userId,
                unreadOnly,
                skip,
                take,
                cancellationToken);

        return notifications.Select(Map).ToList();
    }

    public async Task MarkAsReadAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid notificationId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var notification = await _notificationRepository.GetByIdAsync(
                tenantId,
                companyId,
                notificationId,
                ct);

            if (notification is null
                || notification.RecipientUserId != userId)
            {
                throw new KeyNotFoundException("Notification was not found.");
            }

            notification.MarkAsRead();
            await _notificationRepository.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationDto>> GetByReferenceAsync(
    Guid tenantId,
    Guid companyId,
    string referenceType,
    Guid referenceId,
    CancellationToken cancellationToken = default)
    {
        var notifications = await _notificationRepository.GetByReferenceAsync(
            tenantId,
            companyId,
            referenceType,
            referenceId,
            cancellationToken);

        return notifications.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<NotificationDto>> GetByReferenceTypeAsync(
    Guid tenantId,
    Guid companyId,
    string referenceType,
    CancellationToken cancellationToken = default)
    {
        var notifications = await _notificationRepository.GetByReferenceTypeAsync(
            tenantId,
            companyId,
            referenceType,
            cancellationToken);

        return notifications.Select(Map).ToList();
    }

    private static NotificationDto Map(Notification notification)
    {
        return new NotificationDto(
            notification.Id,
            notification.RecipientUserId,
            notification.Type,
            notification.Channel,
            notification.Status,
            notification.Title,
            notification.Message,
            notification.ReferenceType,
            notification.ReferenceId,
            notification.CreatedAtUtc,
            notification.SentAtUtc,
            notification.ReadAtUtc);
    }
}

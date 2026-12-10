using Accounting.Notifications.Domain.Enums;

namespace Accounting.Notifications.Application.DTOs;

public sealed record CreateNotificationRequest(
    Guid RecipientUserId,
    NotificationType Type,
    NotificationChannel Channel,
    string Title,
    string Message,
    string? ReferenceType = null,
    Guid? ReferenceId = null,
    string? DeduplicationKey = null,
    DateTime? ScheduledAtUtc = null);
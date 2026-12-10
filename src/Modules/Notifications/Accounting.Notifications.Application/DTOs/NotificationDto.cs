using Accounting.Notifications.Domain.Enums;

namespace Accounting.Notifications.Application.DTOs;

public sealed record NotificationDto(
    Guid Id,
    Guid RecipientUserId,
    NotificationType Type,
    NotificationChannel Channel,
    NotificationStatus Status,
    string Title,
    string Message,
    string? ReferenceType,
    Guid? ReferenceId,
    DateTime CreatedAtUtc,
    DateTime? SentAtUtc,
    DateTime? ReadAtUtc);
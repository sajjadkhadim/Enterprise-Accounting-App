using Accounting.Notifications.Domain.Enums;

namespace Accounting.Notifications.Application.DTOs;

public sealed record UpdateNotificationPreferenceRequest(
    NotificationType Type,
    NotificationChannel Channel,
    bool IsEnabled);
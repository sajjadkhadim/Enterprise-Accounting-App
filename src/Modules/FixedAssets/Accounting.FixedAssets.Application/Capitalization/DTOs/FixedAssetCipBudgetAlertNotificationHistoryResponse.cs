using Accounting.Notifications.Application.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetAlertNotificationHistoryResponse(
    Guid CipBudgetAlertId,
    int TotalNotifications,
    int SentNotifications,
    int ReadNotifications,
    int UnreadNotifications,
    DateTime GeneratedAtUtc,
    IReadOnlyList<NotificationDto> Notifications);
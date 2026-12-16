using Accounting.Notifications.Application.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetAlertNotificationDashboardResponse(
    int TotalNotifications,
    int SentNotifications,
    int ReadNotifications,
    int UnreadNotifications,
    int UniqueRecipients,
    decimal ReadRatePercentage,
    DateTime GeneratedAtUtc,
    IReadOnlyList<NotificationDto> RecentNotifications);
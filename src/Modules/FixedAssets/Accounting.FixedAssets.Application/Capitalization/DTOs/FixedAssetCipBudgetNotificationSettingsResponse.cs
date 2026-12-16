namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetNotificationSettingsResponse(
    Guid Id,
    Guid CompanyId,
    bool NotificationsEnabled,
    IReadOnlyList<Guid> RecipientUserIds);
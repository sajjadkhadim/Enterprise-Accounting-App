namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record UpdateMaintenanceNotificationSettingsRequest(
    Guid AccountingBookId,
    bool IsEnabled,
    int DaysBeforeDue);
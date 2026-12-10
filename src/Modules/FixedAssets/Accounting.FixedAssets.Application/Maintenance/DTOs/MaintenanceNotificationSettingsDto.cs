namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceNotificationSettingsDto(
    Guid Id,
    Guid AccountingBookId,
    bool IsEnabled,
    int DaysBeforeDue,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
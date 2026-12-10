namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record UpdateMaintenanceNotificationRecipientRequest(
    Guid AccountingBookId,
    bool IsActive);
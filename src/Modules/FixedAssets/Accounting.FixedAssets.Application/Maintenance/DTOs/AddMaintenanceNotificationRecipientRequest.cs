namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record AddMaintenanceNotificationRecipientRequest(
    Guid AccountingBookId,
    Guid UserId);
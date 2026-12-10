namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceNotificationRecipientDto(
    Guid Id,
    Guid AccountingBookId,
    Guid UserId,
    bool IsActive,
    DateTime CreatedAtUtc);
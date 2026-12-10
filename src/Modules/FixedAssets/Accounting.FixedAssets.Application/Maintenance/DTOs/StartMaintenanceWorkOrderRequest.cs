namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record StartMaintenanceWorkOrderRequest(
    Guid AccountingBookId,
    DateOnly StartedDate);
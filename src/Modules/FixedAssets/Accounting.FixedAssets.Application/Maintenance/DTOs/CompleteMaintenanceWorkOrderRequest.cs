namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record CompleteMaintenanceWorkOrderRequest(
    Guid AccountingBookId,
    DateOnly CompletedDate,
    decimal ActualCost,
    string? CompletionNotes);
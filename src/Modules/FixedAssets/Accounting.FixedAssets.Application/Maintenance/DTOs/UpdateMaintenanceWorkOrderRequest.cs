using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record UpdateMaintenanceWorkOrderRequest(
    Guid AccountingBookId,
    string Title,
    string Description,
    MaintenancePriority Priority,
    string? VendorName,
    string? VendorContact,
    DateOnly ScheduledDate,
    decimal EstimatedCost);
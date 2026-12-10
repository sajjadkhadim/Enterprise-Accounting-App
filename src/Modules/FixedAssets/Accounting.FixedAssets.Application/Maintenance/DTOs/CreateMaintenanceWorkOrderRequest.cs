using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record CreateMaintenanceWorkOrderRequest(
    Guid AccountingBookId,
    Guid FixedAssetId,
    Guid? MaintenanceScheduleId,
    string Title,
    string Description,
    MaintenanceType MaintenanceType,
    MaintenancePriority Priority,
    Guid? VendorId,
    string? VendorName,
    string? VendorContact,
    DateOnly ScheduledDate,
    decimal EstimatedCost,
    string CurrencyCode);
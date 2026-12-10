using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceWorkOrderDto(
    Guid Id,
    Guid FixedAssetId,
    Guid? MaintenanceScheduleId,
    string WorkOrderNumber,
    string Title,
    string Description,
    MaintenanceType MaintenanceType,
    MaintenancePriority Priority,
    MaintenanceStatus Status,
    Guid? VendorId,
    string? VendorName,
    string? VendorContact,
    DateOnly ScheduledDate,
    DateOnly? StartedDate,
    DateOnly? CompletedDate,
    decimal EstimatedCost,
    decimal ActualCost,
    string CurrencyCode,
    string? CompletionNotes,
    Guid CreatedByUserId,
    Guid? CompletedByUserId,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
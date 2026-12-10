using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceScheduleDto(
    Guid Id,
    Guid FixedAssetId,
    string ScheduleName,
    MaintenanceType MaintenanceType,
    MaintenancePriority Priority,
    string Description,
    int IntervalInDays,
    DateOnly StartDate,
    DateOnly? NextDueDate,
    DateOnly? LastCompletedDate,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
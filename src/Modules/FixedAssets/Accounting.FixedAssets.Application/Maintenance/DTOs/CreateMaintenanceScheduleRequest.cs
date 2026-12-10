using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record CreateMaintenanceScheduleRequest(
    Guid AccountingBookId,
    Guid FixedAssetId,
    string ScheduleName,
    MaintenanceType MaintenanceType,
    MaintenancePriority Priority,
    string Description,
    int IntervalInDays,
    DateOnly StartDate);
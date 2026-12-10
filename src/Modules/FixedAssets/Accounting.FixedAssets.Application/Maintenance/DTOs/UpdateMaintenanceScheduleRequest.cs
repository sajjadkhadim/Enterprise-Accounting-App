using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record UpdateMaintenanceScheduleRequest(
    Guid AccountingBookId,
    string ScheduleName,
    MaintenanceType MaintenanceType,
    MaintenancePriority Priority,
    string Description,
    int IntervalInDays);
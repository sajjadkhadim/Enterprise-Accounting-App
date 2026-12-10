namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceDashboardDto(
    int TotalSchedules,
    int ActiveSchedules,
    int DueSchedules,
    int UpcomingSchedules,
    int OverdueWorkOrders,
    int ScheduledWorkOrders,
    int InProgressWorkOrders,
    int CompletedWorkOrders);
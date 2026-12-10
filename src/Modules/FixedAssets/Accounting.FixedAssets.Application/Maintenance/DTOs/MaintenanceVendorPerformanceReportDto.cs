namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceVendorPerformanceReportDto(
    Guid VendorId,
    string VendorName,
    int TotalWorkOrders,
    int CompletedWorkOrders,
    int PendingWorkOrders,
    int CancelledWorkOrders,
    decimal TotalEstimatedCost,
    decimal TotalActualCost,
    decimal CostVariance,
    string CurrencyCode);
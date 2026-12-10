namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceCostReportDto(
    Guid FixedAssetId,
    decimal TotalEstimatedCost,
    decimal TotalActualCost,
    decimal CostVariance,
    int WorkOrderCount,
    string CurrencyCode);
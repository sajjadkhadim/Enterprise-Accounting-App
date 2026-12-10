
using Accounting.FixedAssets.Application.Maintenance.DTOs;

namespace Accounting.FixedAssets.Application.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceService
{
    Task<MaintenanceScheduleDto> CreateScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid createdByUserId,
        CreateMaintenanceScheduleRequest request,
        CancellationToken cancellationToken);

    Task<MaintenanceScheduleDto> UpdateScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid scheduleId,
        UpdateMaintenanceScheduleRequest request,
        CancellationToken cancellationToken);

    Task DeactivateScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid scheduleId,
        Guid accountingBookId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MaintenanceScheduleDto>> GetAllSchedulesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<MaintenanceDashboardDto> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceScheduleDto>> GetSchedulesByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MaintenanceScheduleDto>> GetDueSchedulesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MaintenanceScheduleDto>> GetSchedulesByDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceWorkOrderDto>> GetWorkOrdersByDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default);

    Task<MaintenanceWorkOrderDto> CreateWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid createdByUserId,
        CreateMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken);

    Task StartWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid workOrderId,
        StartMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken);

    Task CompleteWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid workOrderId,
        Guid completedByUserId,
        CompleteMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken);

    Task CancelWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid workOrderId,
        Guid accountingBookId,
        CancellationToken cancellationToken);

    Task UpdateWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid workOrderId,
        UpdateMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken);

    Task ActivateScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid scheduleId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<MaintenanceWorkOrderDto?> GetWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MaintenanceWorkOrderDto>> GetWorkOrdersByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MaintenanceWorkOrderDto>> GetWorkOrdersByStatusAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Accounting.FixedAssets.Domain.Maintenance.Enums.MaintenanceStatus status,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MaintenanceCostReportDto>> GetMaintenanceCostReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorPerformanceReportDto>> GetVendorPerformanceReportAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default);
}


using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Maintenance.DTOs;
using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;

namespace Accounting.FixedAssets.Application.Maintenance.Services;

public sealed class FixedAssetMaintenanceService : IFixedAssetMaintenanceService
{
    private readonly IFixedAssetMaintenanceScheduleRepository _scheduleRepository;
    private readonly IFixedAssetMaintenanceWorkOrderRepository _workOrderRepository;
    private readonly IFixedAssetMaintenanceVendorRepository _vendorRepository;
    private readonly IFixedAssetMaintenanceNotificationSettingsRepository _notificationSettingsRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FixedAssetMaintenanceService(
        IFixedAssetMaintenanceScheduleRepository scheduleRepository,
        IFixedAssetMaintenanceWorkOrderRepository workOrderRepository,
        IFixedAssetMaintenanceVendorRepository vendorRepository,
        IFixedAssetMaintenanceNotificationSettingsRepository notificationSettingsRepository,
        IUnitOfWork unitOfWork)
    {
        _scheduleRepository = scheduleRepository;
        _workOrderRepository = workOrderRepository;
        _vendorRepository = vendorRepository;
        _notificationSettingsRepository = notificationSettingsRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<MaintenanceScheduleDto> CreateScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid createdByUserId,
        CreateMaintenanceScheduleRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var schedule = new FixedAssetMaintenanceSchedule(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.FixedAssetId,
                request.ScheduleName,
                request.MaintenanceType,
                request.Priority,
                request.Description,
                request.IntervalInDays,
                request.StartDate);

            await _scheduleRepository.AddAsync(schedule, ct);
            await _scheduleRepository.SaveChangesAsync(ct);

            return MapSchedule(schedule);
        }, cancellationToken);
    }

    public async Task<MaintenanceScheduleDto> UpdateScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid scheduleId,
        UpdateMaintenanceScheduleRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var schedule = await _scheduleRepository.GetByIdAsync(
                tenantId, companyId, request.AccountingBookId, scheduleId, ct)
                ?? throw new InvalidOperationException("Maintenance schedule was not found.");

            schedule.Update(
                request.ScheduleName,
                request.MaintenanceType,
                request.Priority,
                request.Description,
                request.IntervalInDays);

            await _scheduleRepository.SaveChangesAsync(ct);

            return MapSchedule(schedule);
        }, cancellationToken);
    }

    public async Task DeactivateScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid scheduleId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var schedule = await _scheduleRepository.GetByIdAsync(
                tenantId, companyId, accountingBookId, scheduleId, ct)
                ?? throw new InvalidOperationException("Maintenance schedule was not found.");

            schedule.Deactivate();
            await _scheduleRepository.SaveChangesAsync(ct);
            return schedule.Id;
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<MaintenanceScheduleDto>> GetAllSchedulesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var schedules = await _scheduleRepository.GetAllAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return schedules.Select(MapSchedule).ToList();
    }

    public async Task<IReadOnlyList<MaintenanceScheduleDto>> GetSchedulesByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        var schedules = await _scheduleRepository.GetByAssetAsync(
            tenantId, companyId, accountingBookId, fixedAssetId, cancellationToken);

        return schedules.Select(MapSchedule).ToList();
    }

    public async Task<IReadOnlyList<MaintenanceScheduleDto>> GetDueSchedulesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default)
    {
        var schedules = await _scheduleRepository.GetDueSchedulesAsync(
            tenantId, companyId, accountingBookId, asOfDate, cancellationToken);

        return schedules.Select(MapSchedule).ToList();
    }

    public async Task<IReadOnlyList<MaintenanceScheduleDto>> GetSchedulesByDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        var schedules = await _scheduleRepository.GetSchedulesDueBetweenAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return schedules
            .Select(schedule => new MaintenanceScheduleDto(
                Id: schedule.Id,
                FixedAssetId: schedule.FixedAssetId,
                ScheduleName: schedule.ScheduleName,
                MaintenanceType: schedule.MaintenanceType,
                Priority: schedule.Priority,
                Description: schedule.Description,
                IntervalInDays: schedule.IntervalInDays,
                StartDate: schedule.StartDate,
                NextDueDate: schedule.NextDueDate,
                LastCompletedDate: schedule.LastCompletedDate,
                IsActive: schedule.IsActive,
                CreatedAtUtc: schedule.CreatedAtUtc,
                UpdatedAtUtc: schedule.UpdatedAtUtc))
            .ToList();
    }

    public async Task<IReadOnlyList<MaintenanceWorkOrderDto>> GetWorkOrdersByDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        var workOrders = await _workOrderRepository.GetByDateRangeAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return workOrders.Select(MapWorkOrder).ToList();
    }

    public async Task<MaintenanceWorkOrderDto> CreateWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid createdByUserId,
        CreateMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            if (request.MaintenanceScheduleId.HasValue)
            {
                var schedule = await _scheduleRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    request.MaintenanceScheduleId.Value,
                    ct);

                if (schedule is null)
                    throw new InvalidOperationException("Maintenance schedule was not found.");

                if (schedule.FixedAssetId != request.FixedAssetId)
                    throw new InvalidOperationException(
                        "The maintenance schedule belongs to a different asset.");

                if (!schedule.IsActive)
                    throw new InvalidOperationException("The maintenance schedule is inactive.");
            }

            if (request.VendorId.HasValue)
            {
                var vendor = await _vendorRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.VendorId.Value,
                    ct);

                if (vendor is null || !vendor.IsActive)
                    throw new InvalidOperationException(
                        "The selected maintenance vendor does not exist or is inactive.");
            }

            var workOrderNumber = await GenerateWorkOrderNumberAsync(
                tenantId, companyId, request.AccountingBookId, ct);

            var workOrder = new FixedAssetMaintenanceWorkOrder(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.FixedAssetId,
                request.MaintenanceScheduleId,
                workOrderNumber,
                request.Title,
                request.Description,
                request.MaintenanceType,
                request.Priority,
                request.VendorId,
                request.VendorName,
                request.VendorContact,
                request.ScheduledDate,
                request.EstimatedCost,
                request.CurrencyCode,
                createdByUserId);

            await _workOrderRepository.AddAsync(workOrder, ct);
            await _workOrderRepository.SaveChangesAsync(ct);

            return MapWorkOrder(workOrder);
        }, cancellationToken);
    }

    public async Task StartWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid workOrderId,
        StartMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var workOrder = await _workOrderRepository.GetForUpdateAsync(
                tenantId, companyId, request.AccountingBookId, workOrderId, ct)
                ?? throw new InvalidOperationException("Maintenance work order was not found.");

            workOrder.Start(request.StartedDate);
            await _workOrderRepository.SaveChangesAsync(ct);
            return workOrder.Id;
        }, cancellationToken);
    }

    public async Task CompleteWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid workOrderId,
        Guid completedByUserId,
        CompleteMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var workOrder = await _workOrderRepository.GetForUpdateAsync(
                tenantId, companyId, request.AccountingBookId, workOrderId, ct)
                ?? throw new InvalidOperationException("Maintenance work order was not found.");

            workOrder.Complete(
                request.CompletedDate,
                request.ActualCost,
                request.CompletionNotes,
                completedByUserId);

            if (workOrder.MaintenanceScheduleId.HasValue)
            {
                var schedule = await _scheduleRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    workOrder.MaintenanceScheduleId.Value,
                    ct)
                    ?? throw new InvalidOperationException("Linked maintenance schedule was not found.");

                schedule.Complete(request.CompletedDate);

                await _scheduleRepository.SaveChangesAsync(ct);
            }

            await _workOrderRepository.SaveChangesAsync(ct);
            return workOrder.Id;
        }, cancellationToken);
    }

    public async Task CancelWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid workOrderId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var workOrder = await _workOrderRepository.GetForUpdateAsync(
                tenantId, companyId, accountingBookId, workOrderId, ct)
                ?? throw new InvalidOperationException("Maintenance work order was not found.");

            workOrder.Cancel();
            await _workOrderRepository.SaveChangesAsync(ct);
            return workOrder.Id;
        }, cancellationToken);
    }

    public async Task UpdateWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid workOrderId,
        UpdateMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var workOrder = await _workOrderRepository.GetForUpdateAsync(
                tenantId, companyId, request.AccountingBookId, workOrderId, ct)
                ?? throw new InvalidOperationException("Maintenance work order was not found.");

            if (request.VendorId.HasValue)
            {
                var vendor = await _vendorRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.VendorId.Value,
                    ct);

                if (vendor is null || !vendor.IsActive)
                    throw new InvalidOperationException(
                        "The selected maintenance vendor does not exist or is inactive.");
            }

            workOrder.UpdateDetails(
                request.Title,
                request.Description,
                request.Priority,
                request.VendorId,
                request.VendorName,
                request.VendorContact,
                request.ScheduledDate,
                request.EstimatedCost);

            await _workOrderRepository.SaveChangesAsync(ct);
            return workOrder.Id;
        }, cancellationToken);
    }

    public async Task ActivateScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid scheduleId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var schedule = await _scheduleRepository.GetByIdAsync(
                tenantId, companyId, accountingBookId, scheduleId, ct)
                ?? throw new InvalidOperationException("Maintenance schedule was not found.");

            schedule.Activate();

            await _scheduleRepository.SaveChangesAsync(ct);
            return schedule.Id;
        }, cancellationToken);
    }

    public async Task<MaintenanceWorkOrderDto?> GetWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken = default)
    {
        var workOrder = await _workOrderRepository.GetByIdAsync(
            tenantId, companyId, accountingBookId, workOrderId, cancellationToken);

        return workOrder is null ? null : MapWorkOrder(workOrder);
    }

    public async Task<IReadOnlyList<MaintenanceWorkOrderDto>> GetWorkOrdersByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        var workOrders = await _workOrderRepository.GetByAssetAsync(
            tenantId, companyId, accountingBookId, fixedAssetId, cancellationToken);

        return workOrders.Select(MapWorkOrder).ToList();
    }

    public async Task<IReadOnlyList<MaintenanceWorkOrderDto>> GetWorkOrdersByStatusAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        MaintenanceStatus status,
        CancellationToken cancellationToken = default)
    {
        var workOrders = await _workOrderRepository.GetByStatusAsync(
            tenantId, companyId, accountingBookId, status, cancellationToken);

        return workOrders.Select(MapWorkOrder).ToList();
    }

    public async Task<MaintenanceDashboardDto> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default)
    {
        var schedules = await _scheduleRepository.GetAllAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        var workOrders = await _workOrderRepository.GetByDateRangeAsync(
            tenantId,
            companyId,
            accountingBookId,
            DateOnly.MinValue,
            DateOnly.MaxValue,
            cancellationToken);

        var settings = await _notificationSettingsRepository.GetAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        var upcomingSchedules = 0;

        if (settings is not null &&
            settings.IsEnabled &&
            settings.DaysBeforeDue > 0)
        {
            DateOnly reminderEndDate;

            try
            {
                reminderEndDate = asOfDate.AddDays(settings.DaysBeforeDue);
            }
            catch (ArgumentOutOfRangeException)
            {
                reminderEndDate = DateOnly.MaxValue;
            }

            var upcoming = await _scheduleRepository.GetSchedulesDueBetweenAsync(
                tenantId,
                companyId,
                accountingBookId,
                asOfDate.AddDays(1),
                reminderEndDate,
                cancellationToken);

            upcomingSchedules = upcoming.Count;
        }

        return new MaintenanceDashboardDto(
            TotalSchedules: schedules.Count,
            ActiveSchedules: schedules.Count(x => x.IsActive),
            DueSchedules: schedules.Count(x =>
                x.IsActive && x.NextDueDate.HasValue && x.NextDueDate.Value <= asOfDate),
            UpcomingSchedules: upcomingSchedules,
            OverdueWorkOrders: workOrders.Count(x => x.Status == MaintenanceStatus.Overdue),
            ScheduledWorkOrders: workOrders.Count(x => x.Status == MaintenanceStatus.Scheduled),
            InProgressWorkOrders: workOrders.Count(x => x.Status == MaintenanceStatus.InProgress),
            CompletedWorkOrders: workOrders.Count(x => x.Status == MaintenanceStatus.Completed));
    }

    private async Task<string> GenerateWorkOrderNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var number = $"MWO-{datePart}-{Guid.NewGuid():N}";

            var exists = await _workOrderRepository.ExistsByWorkOrderNumberAsync(
                tenantId,
                companyId,
                accountingBookId,
                number,
                cancellationToken);

            if (!exists)
                return number;
        }

        throw new InvalidOperationException(
            "Unable to generate a unique maintenance work order number.");
    }

    private static MaintenanceScheduleDto MapSchedule(
        FixedAssetMaintenanceSchedule schedule)
    {
        return new MaintenanceScheduleDto(
            schedule.Id,
            schedule.FixedAssetId,
            schedule.ScheduleName,
            schedule.MaintenanceType,
            schedule.Priority,
            schedule.Description,
            schedule.IntervalInDays,
            schedule.StartDate,
            schedule.NextDueDate,
            schedule.LastCompletedDate,
            schedule.IsActive,
            schedule.CreatedAtUtc,
            schedule.UpdatedAtUtc);
    }

    private static MaintenanceWorkOrderDto MapWorkOrder(
        FixedAssetMaintenanceWorkOrder workOrder)
    {
        return new MaintenanceWorkOrderDto(
            workOrder.Id,
            workOrder.FixedAssetId,
            workOrder.MaintenanceScheduleId,
            workOrder.WorkOrderNumber,
            workOrder.Title,
            workOrder.Description,
            workOrder.MaintenanceType,
            workOrder.Priority,
            workOrder.Status,
            workOrder.VendorId,
            workOrder.VendorName,
            workOrder.VendorContact,
            workOrder.ScheduledDate,
            workOrder.StartedDate,
            workOrder.CompletedDate,
            workOrder.EstimatedCost,
            workOrder.ActualCost,
            workOrder.CurrencyCode,
            workOrder.CompletionNotes,
            workOrder.CreatedByUserId,
            workOrder.CompletedByUserId,
            workOrder.CreatedAtUtc,
            workOrder.UpdatedAtUtc);
    }

    public async Task<IReadOnlyList<MaintenanceCostReportDto>> GetMaintenanceCostReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        var workOrders = await _workOrderRepository.GetByDateRangeAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return workOrders
            .Where(x => x.Status == MaintenanceStatus.Completed)
            .GroupBy(x => new { x.FixedAssetId, x.CurrencyCode })
            .Select(group =>
            {
                var estimatedCost = group.Sum(x => x.EstimatedCost);
                var actualCost = group.Sum(x => x.ActualCost);

                return new MaintenanceCostReportDto(
                    FixedAssetId: group.Key.FixedAssetId,
                    TotalEstimatedCost: estimatedCost,
                    TotalActualCost: actualCost,
                    CostVariance: actualCost - estimatedCost,
                    WorkOrderCount: group.Count(),
                    CurrencyCode: group.Key.CurrencyCode);
            })
            .OrderByDescending(x => x.TotalActualCost)
            .ToList();
    }

    public async Task<IReadOnlyList<MaintenanceVendorPerformanceReportDto>> GetVendorPerformanceReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        var workOrders = await _workOrderRepository.GetByDateRangeAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        var vendors = await _vendorRepository.GetAllAsync(
            tenantId,
            companyId,
            includeInactive: true,
            cancellationToken);

        var vendorNames = vendors.ToDictionary(
            x => x.Id,
            x => x.VendorName);

        return workOrders
            .Where(x => x.VendorId.HasValue)
            .GroupBy(x => new
            {
                VendorId = x.VendorId!.Value,
                x.CurrencyCode
            })
            .Select(group =>
            {
                var completed = group.Count(
                    x => x.Status == MaintenanceStatus.Completed);

                var cancelled = group.Count(
                    x => x.Status == MaintenanceStatus.Cancelled);

                var estimatedCost = group.Sum(x => x.EstimatedCost);
                var actualCost = group.Sum(x => x.ActualCost);

                return new MaintenanceVendorPerformanceReportDto(
                    VendorId: group.Key.VendorId,
                    VendorName: vendorNames.TryGetValue(
                        group.Key.VendorId,
                        out var name)
                        ? name
                        : group.First().VendorName ?? "Unknown Vendor",
                    TotalWorkOrders: group.Count(),
                    CompletedWorkOrders: completed,
                    PendingWorkOrders: group.Count() - completed - cancelled,
                    CancelledWorkOrders: cancelled,
                    TotalEstimatedCost: estimatedCost,
                    TotalActualCost: actualCost,
                    CostVariance: actualCost - estimatedCost,
                    CurrencyCode: group.Key.CurrencyCode);
            })
            .OrderByDescending(x => x.TotalActualCost)
            .ToList();
    }
}

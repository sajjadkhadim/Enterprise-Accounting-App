
using Accounting.FixedAssets.Domain.Maintenance.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceScheduleRepository
{
    Task<FixedAssetMaintenanceSchedule?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid scheduleId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetDueSchedulesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetSchedulesDueOnDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly dueDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetSchedulesDueBetweenAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetMaintenanceSchedule schedule,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}

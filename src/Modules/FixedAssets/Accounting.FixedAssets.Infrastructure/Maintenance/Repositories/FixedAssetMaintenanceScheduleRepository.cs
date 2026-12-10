
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;

public sealed class FixedAssetMaintenanceScheduleRepository
    : IFixedAssetMaintenanceScheduleRepository
{
    private readonly AppDbContext _context;

    public FixedAssetMaintenanceScheduleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetMaintenanceSchedule?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid scheduleId,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetMaintenanceSchedule>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == scheduleId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetMaintenanceSchedule>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId)
            .OrderBy(x => x.NextDueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetDueSchedulesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetMaintenanceSchedule>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.IsActive &&
                x.NextDueDate.HasValue &&
                x.NextDueDate.Value <= asOfDate)
            .OrderBy(x => x.NextDueDate)
            .ThenBy(x => x.Priority)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetSchedulesDueOnDateAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    DateOnly dueDate,
    CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceSchedule>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.IsActive &&
                x.NextDueDate == dueDate)
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.ScheduleName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetSchedulesDueBetweenAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    DateOnly fromDate,
    DateOnly toDate,
    CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        return await _context.Set<FixedAssetMaintenanceSchedule>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.IsActive &&
                x.NextDueDate >= fromDate &&
                x.NextDueDate <= toDate)
            .OrderBy(x => x.NextDueDate)
            .ThenBy(x => x.Priority)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceSchedule>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceSchedule>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId)
            .OrderBy(x => x.NextDueDate)
            .ThenBy(x => x.ScheduleName)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceSchedule schedule,
        CancellationToken cancellationToken)
    {
        await _context.Set<FixedAssetMaintenanceSchedule>()
            .AddAsync(schedule, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

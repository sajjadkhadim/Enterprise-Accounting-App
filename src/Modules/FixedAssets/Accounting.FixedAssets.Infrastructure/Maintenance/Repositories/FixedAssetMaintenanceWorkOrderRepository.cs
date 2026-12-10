
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;

public sealed class FixedAssetMaintenanceWorkOrderRepository
    : IFixedAssetMaintenanceWorkOrderRepository
{
    private readonly AppDbContext _context;

    public FixedAssetMaintenanceWorkOrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetMaintenanceWorkOrder?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetMaintenanceWorkOrder>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == workOrderId,
                cancellationToken);
    }

    public async Task<FixedAssetMaintenanceWorkOrder?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetMaintenanceWorkOrder>()
            .FromSqlInterpolated($"""
                SELECT * FROM fixed_asset_maintenance_work_orders
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                  AND id = {workOrderId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceWorkOrder>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetMaintenanceWorkOrder>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId)
            .OrderByDescending(x => x.ScheduledDate)
            .ThenBy(x => x.WorkOrderNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceWorkOrder>> GetByStatusAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        MaintenanceStatus status,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetMaintenanceWorkOrder>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Status == status)
            .OrderBy(x => x.ScheduledDate)
            .ThenByDescending(x => x.Priority)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceWorkOrder>> GetByDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken)
    {
        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        return await _context.Set<FixedAssetMaintenanceWorkOrder>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.ScheduledDate >= fromDate &&
                x.ScheduledDate <= toDate)
            .OrderBy(x => x.ScheduledDate)
            .ThenBy(x => x.WorkOrderNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByWorkOrderNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string workOrderNumber,
        CancellationToken cancellationToken)
    {
        var normalizedNumber = workOrderNumber.Trim().ToUpperInvariant();

        return await _context.Set<FixedAssetMaintenanceWorkOrder>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.WorkOrderNumber == normalizedNumber,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceWorkOrder>> GetOverdueCandidatesAsync(
    DateOnly currentDate,
    CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceWorkOrder>()
            .IgnoreQueryFilters()
            .Where(x =>
                x.Status == MaintenanceStatus.Scheduled &&
                x.ScheduledDate < currentDate)
            .OrderBy(x => x.ScheduledDate)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceWorkOrder workOrder,
        CancellationToken cancellationToken)
    {
        await _context.Set<FixedAssetMaintenanceWorkOrder>()
            .AddAsync(workOrder, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

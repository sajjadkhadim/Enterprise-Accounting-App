
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.StockLedger.Repositories;

public class InventoryStockLedgerRepository : IInventoryStockLedgerRepository
{
    private readonly AppDbContext _context;

    public InventoryStockLedgerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryStockLedgerEntry?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid entryId,
        CancellationToken ct = default)
    {
        return await _context.Set<InventoryStockLedgerEntry>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == entryId,
                ct);
    }

    public async Task<IReadOnlyList<InventoryStockLedgerEntry>> GetByItemAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid? warehouseId = null,
        Guid? warehouseLocationId = null,
        CancellationToken ct = default)
    {
        var query = _context.Set<InventoryStockLedgerEntry>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId
                        && x.InventoryItemId == inventoryItemId);

        if (warehouseId.HasValue)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        if (warehouseLocationId.HasValue)
            query = query.Where(
                x => x.WarehouseLocationId == warehouseLocationId.Value);

        return await query
            .OrderBy(x => x.TransactionDateUtc)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<InventoryStockLedgerEntry>> GetBySourceAsync(
        Guid tenantId,
        Guid companyId,
        string sourceType,
        Guid sourceId,
        CancellationToken ct = default)
    {
        return await _context.Set<InventoryStockLedgerEntry>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId
                        && x.SourceType == sourceType
                        && x.SourceId == sourceId)
            .OrderBy(x => x.TransactionDateUtc)
            .ToListAsync(ct);
    }

    public async Task<decimal> GetOnHandQuantityAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        Guid? warehouseLocationId = null,
        CancellationToken ct = default)
    {
        var query = _context.Set<InventoryStockLedgerEntry>()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId
                        && x.InventoryItemId == inventoryItemId
                        && x.WarehouseId == warehouseId);

        if (warehouseLocationId.HasValue)
        {
            query = query.Where(
                x => x.WarehouseLocationId == warehouseLocationId.Value);
        }

        return await query.SumAsync(x => x.QuantityChange, ct);
    }

    public async Task<IReadOnlyList<InventoryStockLedgerEntry>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid? warehouseId = null,
        CancellationToken ct = default)
    {
        var query = _context.Set<InventoryStockLedgerEntry>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId);

        if (warehouseId.HasValue)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        return await query
            .OrderBy(x => x.InventoryItemId)
            .ThenBy(x => x.WarehouseId)
            .ThenBy(x => x.WarehouseLocationId)
            .ThenBy(x => x.TransactionDateUtc)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        InventoryStockLedgerEntry entry,
        CancellationToken ct = default)
    {
        await _context.Set<InventoryStockLedgerEntry>().AddAsync(entry, ct);
    }

    public async Task AddRangeAsync(
        IEnumerable<InventoryStockLedgerEntry> entries,
        CancellationToken ct = default)
    {
        await _context.Set<InventoryStockLedgerEntry>()
            .AddRangeAsync(entries, ct);
    }

    public async Task SaveChangesAsync(
        CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}

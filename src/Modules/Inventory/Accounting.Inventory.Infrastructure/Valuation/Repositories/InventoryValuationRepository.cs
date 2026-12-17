
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.Valuation.Entities;
using Accounting.Inventory.Domain.Valuation.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.Valuation.Repositories;

public sealed class InventoryValuationRepository
    : IInventoryValuationRepository
{
    private readonly AppDbContext _context;

    public InventoryValuationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryValuation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid valuationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryValuation>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == valuationId,
                cancellationToken);
    }

    public async Task<InventoryValuation?> GetByItemAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        Guid? warehouseLocationId,
        string costingMethod,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryValuation>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.InventoryItemId == inventoryItemId
                     && x.WarehouseId == warehouseId
                     && x.WarehouseLocationId == warehouseLocationId
                     && x.CostingMethod == costingMethod
                     && x.CurrencyCode == currencyCode,
                cancellationToken);
    }

    public async Task<IReadOnlyList<InventoryValuation>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid? warehouseId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<InventoryValuation>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId);

        if (warehouseId.HasValue)
        {
            query = query.Where(
                x => x.WarehouseId == warehouseId.Value);
        }

        return await query
            .OrderBy(x => x.InventoryItemId)
            .ThenBy(x => x.WarehouseId)
            .ThenBy(x => x.WarehouseLocationId)
            .ThenBy(x => x.CostingMethod)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        InventoryValuation valuation,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<InventoryValuation>()
            .AddAsync(valuation, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

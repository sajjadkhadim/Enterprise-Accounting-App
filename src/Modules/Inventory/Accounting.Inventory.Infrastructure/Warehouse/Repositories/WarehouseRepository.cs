
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.Warehouse.Interfaces;
using Microsoft.EntityFrameworkCore;
using WarehouseEntity = Accounting.Inventory.Domain.Warehouse.Entities.Warehouse;

namespace Accounting.Inventory.Infrastructure.Warehouse.Repositories;

public sealed class WarehouseRepository : IWarehouseRepository
{
    private readonly AppDbContext _context;

    public WarehouseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<WarehouseEntity?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<WarehouseEntity>()
            .FirstOrDefaultAsync(
                x => x.Id == warehouseId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<WarehouseEntity?> GetByCodeAsync(
        Guid tenantId,
        Guid companyId,
        string warehouseCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<WarehouseEntity>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.WarehouseCode == warehouseCode,
                cancellationToken);
    }

    public async Task<IReadOnlyList<WarehouseEntity>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<WarehouseEntity>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId)
            .OrderBy(x => x.WarehouseCode)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        WarehouseEntity warehouse,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<WarehouseEntity>()
            .AddAsync(warehouse, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

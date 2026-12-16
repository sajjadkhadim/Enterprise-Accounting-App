
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.Warehouse.Entities;
using Accounting.Inventory.Domain.Warehouse.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.Warehouse.Repositories;

public sealed class WarehouseLocationRepository
    : IWarehouseLocationRepository
{
    private readonly AppDbContext _context;

    public WarehouseLocationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<WarehouseLocation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<WarehouseLocation>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.WarehouseId == warehouseId &&
                x.Id == locationId,
                cancellationToken);
    }

    public async Task<WarehouseLocation?> GetByCodeAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        string locationCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<WarehouseLocation>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.WarehouseId == warehouseId &&
                x.LocationCode == locationCode,
                cancellationToken);
    }

    public async Task<IReadOnlyList<WarehouseLocation>> GetAllByWarehouseAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<WarehouseLocation>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.WarehouseId == warehouseId)
            .OrderBy(x => x.LocationCode)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        WarehouseLocation location,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<WarehouseLocation>()
            .AddAsync(location, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

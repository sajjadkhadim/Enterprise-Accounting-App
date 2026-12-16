
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.Item.Entities;
using Accounting.Inventory.Domain.Item.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.Item.Repositories;

public sealed class InventoryItemRepository : IInventoryItemRepository
{
    private readonly AppDbContext _context;

    public InventoryItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryItem?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryItem>()
            .FirstOrDefaultAsync(
                x => x.Id == itemId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<InventoryItem?> GetByCodeAsync(
        Guid tenantId,
        Guid companyId,
        string itemCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryItem>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.ItemCode == itemCode,
                cancellationToken);
    }

    public async Task<IReadOnlyList<InventoryItem>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryItem>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId)
            .OrderBy(x => x.ItemCode)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        InventoryItem item,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<InventoryItem>()
            .AddAsync(item, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

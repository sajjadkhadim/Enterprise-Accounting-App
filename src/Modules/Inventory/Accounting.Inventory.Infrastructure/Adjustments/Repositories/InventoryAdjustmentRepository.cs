
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.Adjustments.Entities;
using Accounting.Inventory.Domain.Adjustments.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.Adjustments.Repositories;

public sealed class InventoryAdjustmentRepository
    : IInventoryAdjustmentRepository
{
    private readonly AppDbContext _context;

    public InventoryAdjustmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryAdjustment?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid adjustmentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryAdjustment>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == adjustmentId,
                cancellationToken);
    }

    public async Task<InventoryAdjustment?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string adjustmentNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryAdjustment>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.AdjustmentNumber == adjustmentNumber,
                cancellationToken);
    }

    public async Task<IReadOnlyList<InventoryAdjustment>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryAdjustment>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId)
            .OrderByDescending(x => x.AdjustmentDateUtc)
            .ThenBy(x => x.AdjustmentNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        InventoryAdjustment adjustment,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<InventoryAdjustment>()
            .AddAsync(adjustment, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

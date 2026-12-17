
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.OpeningBalances.Entities;
using Accounting.Inventory.Domain.OpeningBalances.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.OpeningBalances.Repositories;

public sealed class InventoryOpeningBalanceRepository
    : IInventoryOpeningBalanceRepository
{
    private readonly AppDbContext _context;

    public InventoryOpeningBalanceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryOpeningBalance?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid openingBalanceId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryOpeningBalance>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.Id == openingBalanceId,
                cancellationToken);
    }

    public async Task<InventoryOpeningBalance?> GetByReferenceAsync(
        Guid tenantId,
        Guid companyId,
        string referenceNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryOpeningBalance>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.ReferenceNumber == referenceNumber,
                cancellationToken);
    }

    public async Task<IReadOnlyList<InventoryOpeningBalance>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryOpeningBalance>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderByDescending(x => x.OpeningDateUtc)
            .ThenBy(x => x.ReferenceNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        InventoryOpeningBalance openingBalance,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<InventoryOpeningBalance>()
            .AddAsync(openingBalance, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

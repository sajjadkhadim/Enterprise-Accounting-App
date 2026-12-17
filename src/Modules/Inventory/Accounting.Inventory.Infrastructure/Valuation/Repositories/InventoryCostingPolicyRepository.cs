
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.Valuation.Entities;
using Accounting.Inventory.Domain.Valuation.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.Valuation.Repositories;

public sealed class InventoryCostingPolicyRepository
    : IInventoryCostingPolicyRepository
{
    private readonly AppDbContext _context;

    public InventoryCostingPolicyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryCostingPolicy?> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryCostingPolicy>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task AddAsync(
        InventoryCostingPolicy policy,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<InventoryCostingPolicy>()
            .AddAsync(policy, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

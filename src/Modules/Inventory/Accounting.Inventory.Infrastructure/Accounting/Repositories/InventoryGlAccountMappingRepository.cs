using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.Accounting.Entities;
using Accounting.Inventory.Domain.Accounting.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.Accounting.Repositories;

public sealed class InventoryGlAccountMappingRepository
    : IInventoryGlAccountMappingRepository
{
    private readonly AppDbContext _context;

    public InventoryGlAccountMappingRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<InventoryGlAccountMapping?> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<InventoryGlAccountMapping>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task AddAsync(
        InventoryGlAccountMapping mapping,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<InventoryGlAccountMapping>()
            .AddAsync(mapping, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
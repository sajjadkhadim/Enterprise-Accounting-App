using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Inventory.Domain.Accounting.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.Accounting.Repositories;

public sealed class InventoryAccountingBookRepository
    : IInventoryAccountingBookRepository
{
    private readonly AppDbContext _context;

    public InventoryAccountingBookRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> IsActiveForCompanyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<AccountingBook>()
            .AsNoTracking()
            .AnyAsync(
                book =>
                    book.Id == accountingBookId &&
                    book.TenantId == tenantId &&
                    book.CompanyId == companyId &&
                    book.IsActive,
                cancellationToken);
    }
}
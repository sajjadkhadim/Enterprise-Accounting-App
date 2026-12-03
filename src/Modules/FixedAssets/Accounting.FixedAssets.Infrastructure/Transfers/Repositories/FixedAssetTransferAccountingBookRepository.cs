
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Transfers.Repositories;

public sealed class FixedAssetTransferAccountingBookRepository
    : IFixedAssetTransferAccountingBookRepository
{
    private readonly AppDbContext _context;

    public FixedAssetTransferAccountingBookRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExistsActiveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<AccountingBook>().AnyAsync(
            x => x.Id == accountingBookId &&
                 x.TenantId == tenantId &&
                 x.CompanyId == companyId &&
                 x.IsActive,
            cancellationToken);
    }
}

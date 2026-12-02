using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Transfers.Repositories;

public sealed class FixedAssetTransferRepository : IFixedAssetTransferRepository
{
    private readonly AppDbContext _context;

    public FixedAssetTransferRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetTransfer?> GetByIdAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId, Guid transferId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetTransfer>().FirstOrDefaultAsync(
            x => x.Id == transferId &&
                 x.TenantId == tenantId &&
                 x.CompanyId == companyId &&
                 x.AccountingBookId == accountingBookId,
            cancellationToken);
    }

    public Task AddAsync(
        FixedAssetTransfer transfer,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetTransfer>().AddAsync(transfer, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
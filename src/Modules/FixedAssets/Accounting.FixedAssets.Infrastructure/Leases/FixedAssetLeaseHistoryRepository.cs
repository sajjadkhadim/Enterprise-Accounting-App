
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Leases.Repositories;

public sealed class FixedAssetLeaseHistoryRepository
    : IFixedAssetLeaseHistoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetLeaseHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FixedAssetLeaseHistory>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetLeaseHistory>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.LeaseId == leaseId)
            .OrderByDescending(x => x.OccurredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetLeaseHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetLeaseHistory>()
            .AddAsync(history, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

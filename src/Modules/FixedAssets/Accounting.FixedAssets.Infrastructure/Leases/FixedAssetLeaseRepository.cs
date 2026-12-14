
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Leases.Repositories;

public sealed class FixedAssetLeaseRepository : IFixedAssetLeaseRepository
{
    private readonly AppDbContext _context;

    public FixedAssetLeaseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetLease?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetLease>()
            .FirstOrDefaultAsync(
                x =>
                    x.TenantId == tenantId &&
                    x.CompanyId == companyId &&
                    x.AccountingBookId == accountingBookId &&
                    x.Id == leaseId,
                cancellationToken);
    }

    public async Task<FixedAssetLease?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string leaseNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetLease>()
            .FirstOrDefaultAsync(
                x =>
                    x.TenantId == tenantId &&
                    x.CompanyId == companyId &&
                    x.AccountingBookId == accountingBookId &&
                    x.LeaseNumber == leaseNumber,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetLease>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetLease>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetLease lease,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetLease>()
            .AddAsync(lease, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

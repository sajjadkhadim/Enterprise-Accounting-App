
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Leases.Repositories;

public sealed class FixedAssetLeaseModificationRepository
    : IFixedAssetLeaseModificationRepository
{
    private readonly AppDbContext _context;

    public FixedAssetLeaseModificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FixedAssetLeaseModification>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetLeaseModification>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.LeaseId == leaseId)
            .OrderByDescending(x => x.ModificationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<FixedAssetLeaseModification?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid modificationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetLeaseModification>()
            .FirstOrDefaultAsync(
                x =>
                    x.TenantId == tenantId &&
                    x.CompanyId == companyId &&
                    x.AccountingBookId == accountingBookId &&
                    x.Id == modificationId,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetLeaseModification modification,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetLeaseModification>()
            .AddAsync(modification, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

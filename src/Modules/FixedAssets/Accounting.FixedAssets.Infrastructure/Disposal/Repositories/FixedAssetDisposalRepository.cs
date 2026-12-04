using Accounting.FixedAssets.Domain.Disposal.Entities;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Disposal.Repositories;

public sealed class FixedAssetDisposalRepository : IFixedAssetDisposalRepository
{
    private readonly AppDbContext _context;

    public FixedAssetDisposalRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetDisposal?> GetByIdAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId, Guid disposalId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposal>().FirstOrDefaultAsync(
            x => x.Id == disposalId &&
                 x.TenantId == tenantId &&
                 x.CompanyId == companyId &&
                 x.AccountingBookId == accountingBookId,
            cancellationToken);
    }

    public Task<bool> HasPostedDisposalsAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposal>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.FixedAssetId == fixedAssetId &&
                     x.DisposalDate > date &&
                     x.PostedAtUtc != null,
                cancellationToken);
    }
    
    public Task AddAsync(
        FixedAssetDisposal disposal,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposal>().AddAsync(disposal, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
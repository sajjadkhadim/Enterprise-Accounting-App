
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public class FixedAssetCipCostRepository
    : IFixedAssetCipCostRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipCostRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCipCost?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid costId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipCost>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                  && x.CompanyId == companyId
                  && x.Id == costId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipCost>> GetByProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipCost>()
            .Where(x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.CipProjectId == cipProjectId)
            .OrderByDescending(x => x.TransactionDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCipCost cost,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipCost>()
            .AddAsync(cost, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

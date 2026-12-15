
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public class FixedAssetCipProjectRepository
    : IFixedAssetCipProjectRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCipProject?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipProject>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                  && x.CompanyId == companyId
                  && x.Id == projectId,
                cancellationToken);
    }

    public async Task<FixedAssetCipProject?> GetByCodeAsync(
        Guid tenantId,
        Guid companyId,
        string projectCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipProject>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                  && x.CompanyId == companyId
                  && x.ProjectCode == projectCode,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipProject>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipProject>()
            .Where(x => x.TenantId == tenantId
                     && x.CompanyId == companyId)
            .OrderByDescending(x => x.StartDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCipProject project,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipProject>()
            .AddAsync(project, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

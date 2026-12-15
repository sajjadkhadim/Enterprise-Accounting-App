using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public class FixedAssetCipCapitalizationApprovalRepository
    : IFixedAssetCipCapitalizationApprovalRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipCapitalizationApprovalRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCipCapitalizationApproval?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid approvalId,
        CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetCipCapitalizationApproval>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                  && x.CompanyId == companyId
                  && x.Id == approvalId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipCapitalizationApproval>>
        GetByProjectAsync(
            Guid tenantId,
            Guid companyId,
            Guid cipProjectId,
            CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetCipCapitalizationApproval>()
            .Where(x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.CipProjectId == cipProjectId)
            .OrderByDescending(x => x.RequestedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCipCapitalizationApproval approval,
        CancellationToken cancellationToken = default)
    {
        await _context
            .Set<FixedAssetCipCapitalizationApproval>()
            .AddAsync(approval, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
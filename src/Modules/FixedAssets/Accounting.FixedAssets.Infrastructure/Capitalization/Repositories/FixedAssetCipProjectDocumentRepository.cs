using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public sealed class FixedAssetCipProjectDocumentRepository
    : IFixedAssetCipProjectDocumentRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipProjectDocumentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCipProjectDocument?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipProjectDocument>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.Id == documentId &&
                !x.IsDeleted,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipProjectDocument>>
        GetByProjectAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipProjectDocument>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.CipProjectId == projectId &&
                !x.IsDeleted)
            .OrderByDescending(x => x.UploadedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCipProjectDocument document,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipProjectDocument>()
            .AddAsync(document, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
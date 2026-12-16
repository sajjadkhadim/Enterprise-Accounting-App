using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public sealed class FixedAssetCipProjectDocumentVersionRepository
    : IFixedAssetCipProjectDocumentVersionRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipProjectDocumentVersionRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FixedAssetCipProjectDocumentVersion>>
        GetByDocumentAsync(
            Guid tenantId,
            Guid companyId,
            Guid documentId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipProjectDocumentVersion>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.DocumentId == documentId)
            .OrderByDescending(x => x.VersionNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetLatestVersionNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipProjectDocumentVersion>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.DocumentId == documentId)
            .Select(x => (int?)x.VersionNumber)
            .MaxAsync(cancellationToken) ?? 0;
    }

    public async Task AddAsync(
        FixedAssetCipProjectDocumentVersion version,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipProjectDocumentVersion>()
            .AddAsync(version, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
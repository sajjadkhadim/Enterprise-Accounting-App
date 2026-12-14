
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Accounting.FixedAssets.Domain.Impairment.Enums;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Impairment.Repositories;

public sealed class FixedAssetImpairmentRepository
    : IFixedAssetImpairmentRepository
{
    private readonly AppDbContext _context;

    public FixedAssetImpairmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetImpairment?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetImpairment>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == impairmentId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetImpairment>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetImpairment>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId)
            .OrderByDescending(x => x.AssessmentDate)
            .ThenByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetImpairment>> GetPostedByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetImpairment>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.Status == AssetImpairmentStatus.Posted)
            .OrderBy(x => x.AssessmentDate)
            .ThenBy(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasActiveImpairmentAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetImpairment>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                (x.Status == AssetImpairmentStatus.Draft ||
                 x.Status == AssetImpairmentStatus.Submitted ||
                 x.Status == AssetImpairmentStatus.Approved),
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetImpairment impairment,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetImpairment>()
            .AddAsync(impairment, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

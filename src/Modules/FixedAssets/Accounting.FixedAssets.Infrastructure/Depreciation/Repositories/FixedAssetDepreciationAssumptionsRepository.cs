using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Depreciation.Repositories;

public sealed class FixedAssetDepreciationAssumptionsRepository
    : IFixedAssetDepreciationAssumptionsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetDepreciationAssumptionsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetDepreciationAssumptions?> GetEffectiveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly effectiveDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetDepreciationAssumptions>()
            .AsNoTracking()
            .SingleOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.EffectiveFromDate <= effectiveDate &&
                (!x.EffectiveToDate.HasValue ||
                 x.EffectiveToDate.Value >= effectiveDate),
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetDepreciationAssumptions>> GetHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetDepreciationAssumptions>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId)
            .OrderBy(x => x.EffectiveFromDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<FixedAssetDepreciationAssumptions?> GetCurrentForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetDepreciationAssumptions>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.EffectiveToDate == null)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetDepreciationAssumptions>> GetHistoryThroughDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetDepreciationAssumptions>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.EffectiveFromDate <= throughDate)
            .OrderBy(x => x.EffectiveFromDate)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetDepreciationAssumptions assumptions,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetDepreciationAssumptions>()
            .AddAsync(assumptions, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
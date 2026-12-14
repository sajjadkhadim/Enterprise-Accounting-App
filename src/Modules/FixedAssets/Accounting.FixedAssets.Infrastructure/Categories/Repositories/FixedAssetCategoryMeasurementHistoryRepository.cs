
namespace Accounting.FixedAssets.Infrastructure.Categories.Repositories;

using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

public sealed class FixedAssetCategoryMeasurementHistoryRepository
    : IFixedAssetCategoryMeasurementHistoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCategoryMeasurementHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCategoryMeasurementHistory?> GetEffectiveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetCategoryId,
        DateOnly effectiveDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCategoryMeasurementHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetCategoryId == fixedAssetCategoryId &&
                x.EffectiveFromDate <= effectiveDate &&
                (x.EffectiveToDate == null ||
                 x.EffectiveToDate >= effectiveDate))
            .OrderByDescending(x => x.EffectiveFromDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<FixedAssetCategoryMeasurementHistory?> GetCurrentForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetCategoryId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCategoryMeasurementHistory>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetCategoryId == fixedAssetCategoryId &&
                x.EffectiveToDate == null)
            .OrderByDescending(x => x.EffectiveFromDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCategoryMeasurementHistory>> GetHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetCategoryId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCategoryMeasurementHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetCategoryId == fixedAssetCategoryId)
            .OrderBy(x => x.EffectiveFromDate)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCategoryMeasurementHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCategoryMeasurementHistory>()
            .AddAsync(history, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

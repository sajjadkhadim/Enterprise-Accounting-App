
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Repositories;

public sealed class FixedAssetDashboardRepository
    : IFixedAssetDashboardRepository
{
    private readonly AppDbContext _context;

    public FixedAssetDashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var assets = _context.Set<FixedAsset>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId);

        var totalAssets = await assets.CountAsync(cancellationToken);

        var activeAssets = await assets.CountAsync(
            x => x.Status == FixedAssetStatus.Active,
            cancellationToken);

        var fullyDepreciatedAssets = await assets.CountAsync(
            x => x.Status == FixedAssetStatus.FullyDepreciated,
            cancellationToken);

        var disposedAssets = await assets.CountAsync(
            x => x.Status == FixedAssetStatus.Disposed,
            cancellationToken);

        var writtenOffAssets = await assets.CountAsync(
            x => x.Status == FixedAssetStatus.WrittenOff,
            cancellationToken);

        var currencySummaries = await assets
            .GroupBy(x => x.CurrencyCode)
            .Select(group => new FixedAssetDashboardCurrencySummary(
                group.Key,
                group.Count(),
                group.Sum(x => x.AcquisitionCost),
                group.Sum(x => x.AccumulatedDepreciation),
                group.Sum(x => x.AccumulatedImpairment),
                group.Sum(x => x.RevaluationAdjustment),
                group.Sum(x => x.AcquisitionCost
                    - x.AccumulatedDepreciation
                    - x.AccumulatedImpairment
                    + x.RevaluationAdjustment)))
            .OrderBy(x => x.CurrencyCode)
            .ToListAsync(cancellationToken);

        var categorySummaries = await (
            from asset in assets
            join category in _context.Set<FixedAssetCategory>().AsNoTracking()
                on asset.CategoryId equals category.Id
            group asset by new
            {
                asset.CategoryId,
                category.Name
            }
            into grouped
            select new FixedAssetDashboardCategorySummary(
                grouped.Key.CategoryId,
                grouped.Key.Name,
                grouped.Count(),
                grouped.Sum(x => x.AcquisitionCost
                    - x.AccumulatedDepreciation
                    - x.AccumulatedImpairment
                    + x.RevaluationAdjustment)))
            .OrderBy(x => x.CategoryName)
            .ToListAsync(cancellationToken);

        return new FixedAssetDashboardResponse(
            totalAssets,
            activeAssets,
            fullyDepreciatedAssets,
            disposedAssets,
            writtenOffAssets,
            currencySummaries,
            categorySummaries);
    }
}

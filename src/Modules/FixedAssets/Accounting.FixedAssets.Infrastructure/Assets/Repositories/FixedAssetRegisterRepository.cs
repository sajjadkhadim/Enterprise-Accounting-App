
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Repositories;

public sealed class FixedAssetRegisterRepository : IFixedAssetRegisterRepository
{
    private readonly AppDbContext _context;

    public FixedAssetRegisterRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetRegisterResponse> GetRegisterAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetRegisterQuery query,
        CancellationToken cancellationToken = default)
    {
        var assets = _context.Set<FixedAsset>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId);

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = query.SearchTerm.Trim();

            assets = assets.Where(x =>
                x.AssetCode.Contains(search) ||
                x.Name.Contains(search) ||
                (x.SerialNumber != null && x.SerialNumber.Contains(search)));
        }

        if (query.CategoryId.HasValue)
            assets = assets.Where(x => x.CategoryId == query.CategoryId.Value);

        if (query.Status.HasValue)
            assets = assets.Where(x => (int)x.Status == query.Status.Value);

        if (query.AcquisitionDateFrom.HasValue)
            assets = assets.Where(x =>
                x.AcquisitionDate >= query.AcquisitionDateFrom.Value);

        if (query.AcquisitionDateTo.HasValue)
            assets = assets.Where(x =>
                x.AcquisitionDate <= query.AcquisitionDateTo.Value);

        var totalCount = await assets.CountAsync(cancellationToken);

        var pageItems = await (
            from asset in assets
            join category in _context.Set<FixedAssetCategory>().AsNoTracking()
                on asset.CategoryId equals category.Id
            orderby asset.AssetCode
            select new FixedAssetRegisterItemResponse(
                asset.Id,
                asset.CategoryId,
                category.Name,
                asset.AssetCode,
                asset.Name,
                asset.SerialNumber,
                asset.AcquisitionDate,
                asset.AcquisitionCost,
                asset.ResidualValue,
                asset.AccumulatedDepreciation,
                asset.AccumulatedImpairment,
                asset.RevaluationAdjustment,
                asset.NetBookValue,
                asset.CurrencyCode,
                (int)asset.DepreciationMethod,
                (int)asset.Status))
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new FixedAssetRegisterResponse(
            pageItems,
            query.Page,
            query.PageSize,
            totalCount,
            totalPages);
    }
}

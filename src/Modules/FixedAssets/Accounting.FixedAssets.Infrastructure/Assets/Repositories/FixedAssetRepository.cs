using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Assets.Repositories;

public sealed class FixedAssetRepository : IFixedAssetRepository
{
    private readonly AppDbContext _context;

    public FixedAssetRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAsset?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        CancellationToken cancellationToken = default)
    {
        return GetScopedQuery(tenantId, companyId, accountingBookId)
            .FirstOrDefaultAsync(
                x => x.Id == assetId,
                cancellationToken);
    }

    public Task<FixedAsset?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAsset>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_assets
                WHERE id = {assetId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAsset>> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default)
    {
        return await GetScopedQuery(
                tenantId,
                companyId,
                accountingBookId)
            .AsNoTracking()
            .Where(x => x.AcquisitionDate <= asOfDate)
            .OrderBy(x => x.AssetCode)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(
        FixedAsset asset,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAsset>()
            .AddAsync(asset, cancellationToken)
            .AsTask();
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<FixedAsset> GetScopedQuery(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId)
    {
        return _context.Set<FixedAsset>().Where(
            x => x.TenantId == tenantId &&
                 x.CompanyId == companyId &&
                 x.AccountingBookId == accountingBookId);
    }
}
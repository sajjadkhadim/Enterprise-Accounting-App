using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Depreciation.Repositories;

public sealed class FixedAssetDepreciationVarianceSettingsRepository
    : IFixedAssetDepreciationVarianceSettingsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetDepreciationVarianceSettingsRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetDepreciationVarianceSettings?>
        GetByCompanyAndBookAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetDepreciationVarianceSettings>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task<FixedAssetDepreciationVarianceSettings?>
        GetForUpdateAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetDepreciationVarianceSettings>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_depreciation_variance_settings
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetDepreciationVarianceSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context
            .Set<FixedAssetDepreciationVarianceSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
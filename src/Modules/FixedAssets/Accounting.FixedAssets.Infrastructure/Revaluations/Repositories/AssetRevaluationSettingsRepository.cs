using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Revaluations.Repositories;

public sealed class AssetRevaluationSettingsRepository
    : IAssetRevaluationSettingsRepository
{
    private readonly AppDbContext _context;

    public AssetRevaluationSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<AssetRevaluationSettings?> GetByCompanyAndBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<AssetRevaluationSettings>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public Task<AssetRevaluationSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<AssetRevaluationSettings>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_revaluation_settings
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(
        AssetRevaluationSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<AssetRevaluationSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

using Accounting.FixedAssets.Domain.Disposal.Entities;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Disposal.Repositories;

public sealed class FixedAssetDisposalSettingsRepository
    : IFixedAssetDisposalSettingsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetDisposalSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetDisposalSettings?> GetByCompanyAndBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposalSettings>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public Task<FixedAssetDisposalSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposalSettings>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_disposal_settings
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetDisposalSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetDisposalSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}


using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Repositories;

public sealed class FixedAssetInsuranceSettingsRepository
    : IFixedAssetInsuranceSettingsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetInsuranceSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetInsuranceSettings?> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetInsuranceSettings>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public Task<FixedAssetInsuranceSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetInsuranceSettings>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_insurance_settings
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetInsuranceSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsuranceSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

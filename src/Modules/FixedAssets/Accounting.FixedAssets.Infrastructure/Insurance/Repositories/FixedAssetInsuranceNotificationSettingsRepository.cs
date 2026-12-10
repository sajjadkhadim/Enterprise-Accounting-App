using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Repositories;

public sealed class FixedAssetInsuranceNotificationSettingsRepository
    : IFixedAssetInsuranceNotificationSettingsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetInsuranceNotificationSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetInsuranceNotificationSettings?> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceNotificationSettings>()
            .AsNoTracking()
            .Include(x => x.Recipients)
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task<FixedAssetInsuranceNotificationSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceNotificationSettings>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_insurance_notification_settings
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                FOR UPDATE
                """)
            .Include(x => x.Recipients)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceNotificationSettings>> GetAllEnabledAsync(
         CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetInsuranceNotificationSettings>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Recipients)
            .Where(x => x.RenewalRemindersEnabled)
            .OrderBy(x => x.TenantId)
            .ThenBy(x => x.CompanyId)
            .ThenBy(x => x.AccountingBookId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetInsuranceNotificationSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsuranceNotificationSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
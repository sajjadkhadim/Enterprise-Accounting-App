
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;

public sealed class FixedAssetMaintenanceNotificationSettingsRepository
    : IFixedAssetMaintenanceNotificationSettingsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetMaintenanceNotificationSettingsRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetMaintenanceNotificationSettings?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetMaintenanceNotificationSettings>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceNotificationSettings>> GetAllEnabledAsync(
    CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceNotificationSettings>()
            .IgnoreQueryFilters()
            .Where(x => x.IsEnabled)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceNotificationSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context
            .Set<FixedAssetMaintenanceNotificationSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

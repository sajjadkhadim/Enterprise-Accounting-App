using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public sealed class FixedAssetCipBudgetNotificationSettingsRepository
    : IFixedAssetCipBudgetNotificationSettingsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipBudgetNotificationSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCipBudgetNotificationSettings?> GetByCompanyAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipBudgetNotificationSettings>()
            .Include(x => x.Recipients)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCipBudgetNotificationSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipBudgetNotificationSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
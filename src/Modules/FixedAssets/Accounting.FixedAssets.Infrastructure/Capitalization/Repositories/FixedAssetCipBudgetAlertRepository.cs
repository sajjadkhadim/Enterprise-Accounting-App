using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public sealed class FixedAssetCipBudgetAlertRepository
    : IFixedAssetCipBudgetAlertRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipBudgetAlertRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCipBudgetAlert?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid alertId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipBudgetAlert>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.Id == alertId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipBudgetAlert>> GetByProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipBudgetAlert>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.CipProjectId == projectId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<FixedAssetCipBudgetAlert?>
        GetUnacknowledgedByProjectAndTypeAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            string alertType,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipBudgetAlert>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.CipProjectId == projectId &&
                     x.AlertType == alertType &&
                     !x.IsAcknowledged,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipBudgetAlert>> GetUnacknowledgedUnresolvedAsync(
            Guid tenantId,
            Guid companyId,
            CancellationToken ct = default)
    {
        return await _context.Set<FixedAssetCipBudgetAlert>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                !x.IsAcknowledged &&
                !x.IsResolved)
            .OrderBy(x => x.CreatedAtUtc)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        FixedAssetCipBudgetAlert alert,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipBudgetAlert>()
            .AddAsync(alert, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
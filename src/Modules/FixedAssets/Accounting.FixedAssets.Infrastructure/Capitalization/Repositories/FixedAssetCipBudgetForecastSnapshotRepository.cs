
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public sealed class FixedAssetCipBudgetForecastSnapshotRepository
    : IFixedAssetCipBudgetForecastSnapshotRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipBudgetForecastSnapshotRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FixedAssetCipBudgetForecastSnapshot>>
        GetByProjectAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipBudgetForecastSnapshot>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.CipProjectId == projectId)
            .OrderByDescending(x => x.ForecastedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCipBudgetForecastSnapshot snapshot,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipBudgetForecastSnapshot>()
            .AddAsync(snapshot, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}


using Accounting.FixedAssets.Domain.Retirement.Entities;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Retirement.Repositories;

public sealed class FixedAssetRetirementHistoryRepository
    : IFixedAssetRetirementHistoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetRetirementHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        FixedAssetRetirementHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetRetirementHistory>()
            .AddAsync(history, cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetRetirementHistory>>
        GetByRetirementIdAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid retirementId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetRetirementHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.RetirementId == retirementId)
            .OrderByDescending(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

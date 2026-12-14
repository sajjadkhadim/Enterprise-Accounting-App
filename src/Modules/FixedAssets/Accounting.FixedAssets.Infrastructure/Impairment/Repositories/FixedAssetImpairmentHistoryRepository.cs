
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Impairment.Repositories;

public sealed class FixedAssetImpairmentHistoryRepository
    : IFixedAssetImpairmentHistoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetImpairmentHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        FixedAssetImpairmentHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetImpairmentHistory>()
            .AddAsync(history, cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetImpairmentHistory>> GetByImpairmentIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetImpairmentHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.ImpairmentId == impairmentId)
            .OrderByDescending(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

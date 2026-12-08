
using Accounting.FixedAssets.Domain.Reconciliation.Entities;
using Accounting.FixedAssets.Domain.Reconciliation.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Persistence.Reconciliation.Repositories;

public sealed class FixedAssetBalanceHistoryRepository
    : IFixedAssetBalanceHistoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetBalanceHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        FixedAssetBalanceHistory history,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(history);

        await _context.Set<FixedAssetBalanceHistory>()
            .AddAsync(history, cancellationToken);
    }

    public Task<FixedAssetBalanceHistory?> GetLatestAsync(
        Guid tenantId,
        Guid fixedAssetId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetBalanceHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.FixedAssetId == fixedAssetId &&
                x.EffectiveDate <= asOfDate)
            .OrderByDescending(x => x.EffectiveDate)
            .ThenByDescending(x => x.RecordedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetBalanceHistory>>
        GetByAccountingBookAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            DateOnly asOfDate,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBalanceHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.EffectiveDate <= asOfDate)
            .OrderBy(x => x.FixedAssetId)
            .ThenBy(x => x.EffectiveDate)
            .ThenBy(x => x.RecordedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetBalanceHistory>>
        GetByAssetAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid fixedAssetId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        return await _context.Set<FixedAssetBalanceHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId)
            .OrderBy(x => x.EffectiveDate)
            .ThenBy(x => x.RecordedAtUtc)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}

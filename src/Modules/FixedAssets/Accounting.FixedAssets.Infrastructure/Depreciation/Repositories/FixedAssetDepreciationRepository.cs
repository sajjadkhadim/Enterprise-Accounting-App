
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Depreciation.Repositories;

public sealed class FixedAssetDepreciationRepository
    : IFixedAssetDepreciationRepository
{
    private readonly AppDbContext _context;

    public FixedAssetDepreciationRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetDepreciation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid depreciationId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDepreciation>().FirstOrDefaultAsync(
            x => x.Id == depreciationId &&
                 x.TenantId == tenantId &&
                 x.CompanyId == companyId &&
                 x.AccountingBookId == accountingBookId,
            cancellationToken);
    }

    public Task<FixedAssetDepreciation?> GetByAssetAndPeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDepreciation>().FirstOrDefaultAsync(
            x => x.TenantId == tenantId &&
                 x.CompanyId == companyId &&
                 x.AccountingBookId == accountingBookId &&
                 x.FixedAssetId == assetId &&
                 x.PeriodStartDate == periodStartDate &&
                 x.PeriodEndDate == periodEndDate,
            cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetDepreciation>> GetDraftsForUpdateAsync(
        Guid tenantId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetDepreciation>()
            .FromSqlInterpolated($@"
            SELECT d.*, d.xmin
            FROM fixed_asset_depreciations AS d
            WHERE d.tenant_id = {tenantId}
              AND d.fixed_asset_id = {fixedAssetId}
              AND d.status = {(int)DepreciationEntryStatus.Draft}
            FOR UPDATE OF d")
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasRecordsAfterDateAsync(
        Guid tenantId,
        Guid assetId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDepreciation>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.FixedAssetId == assetId &&
                     x.PeriodEndDate > date &&
                     x.Status != DepreciationEntryStatus.Cancelled &&
                     x.Status != DepreciationEntryStatus.Reversed,
                cancellationToken);
    }

    public Task<bool> HasDraftRecordsAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDepreciation>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == assetId &&
                x.PeriodEndDate > date &&
                x.Status == DepreciationEntryStatus.Draft,
                cancellationToken);
    }

    public Task<bool> HasPostedRecordsAfterDateAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    Guid assetId,
    DateOnly date,
    CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDepreciation>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.FixedAssetId == assetId &&
                     x.PeriodEndDate > date &&
                     x.Status == DepreciationEntryStatus.Posted,
                cancellationToken);
    }

    public Task<decimal> GetTotalUnitsProducedAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDepreciation>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == assetId &&
                (x.Status == DepreciationEntryStatus.Posted ||
                 x.Status == DepreciationEntryStatus.NoDepreciation) &&
                x.UnitsProduced.HasValue)
            .Select(x => x.UnitsProduced!.Value)
            .SumAsync(cancellationToken);
    }

    public async Task<decimal> GetPostedDepreciationTotalUpToDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetDepreciation>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.Status == DepreciationEntryStatus.Posted &&
                x.PeriodEndDate <= throughDate)
            .SumAsync(
                x => x.DepreciationAmount,
                cancellationToken);
    }

    public async Task<decimal> GetPostedDepreciationTotalAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly afterDate,
        CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetDepreciation>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.Status == DepreciationEntryStatus.Posted &&
                x.PeriodEndDate > afterDate)
            .SumAsync(
                x => x.DepreciationAmount,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetDepreciation>> GetPostedByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetDepreciation>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.Status == DepreciationEntryStatus.Posted &&
                x.PeriodEndDate <= throughDate)
            .OrderBy(x => x.PeriodStartDate)
            .ThenBy(x => x.PeriodEndDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetDepreciation>> GetHistoricalMovementsThroughDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default)
    {
        var endOfDateUtc = throughDate.ToDateTime(
            TimeOnly.MaxValue,
            DateTimeKind.Utc);

        return await _context.Set<FixedAssetDepreciation>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.PeriodEndDate <= throughDate &&
                x.PostedAtUtc != null &&
                x.PostedAtUtc <= endOfDateUtc &&
                (x.Status != DepreciationEntryStatus.Reversed ||
                 x.ReversedAtUtc > endOfDateUtc))
            .OrderBy(x => x.PeriodStartDate)
            .ThenBy(x => x.PeriodEndDate)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(
        FixedAssetDepreciation depreciation,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDepreciation>()
            .AddAsync(depreciation, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

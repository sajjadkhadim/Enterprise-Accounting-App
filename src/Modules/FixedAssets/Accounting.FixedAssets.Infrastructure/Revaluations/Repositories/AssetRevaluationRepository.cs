
using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Revaluations.Repositories;

public sealed class AssetRevaluationRepository : IAssetRevaluationRepository
{
    private readonly AppDbContext _context;

    public AssetRevaluationRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<AssetRevaluation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<AssetRevaluation>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.Id == revaluationId,
                cancellationToken);
    }

    public async Task<AssetRevaluation?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<AssetRevaluation>()
            .FromSqlInterpolated($@"
                SELECT *
                FROM fixed_asset_revaluations
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                  AND id = {revaluationId}
                FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> ExistsByReferenceNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string referenceNumber,
        CancellationToken cancellationToken = default)
    {
        var normalizedReference = referenceNumber.Trim().ToUpperInvariant();

        return _context.Set<AssetRevaluation>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.ReferenceNumber == normalizedReference,
                cancellationToken);
    }

    public async Task<IReadOnlyList<AssetRevaluation>> GetPostedByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<AssetRevaluation>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.Status == AssetRevaluationStatus.Posted &&
                x.RevaluationDate <= throughDate)
            .OrderBy(x => x.RevaluationDate)
            .ThenBy(x => x.CreatedAtUtc)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AssetRevaluation>> GetHistoricalMovementsThroughDateAsync(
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

    return await _context.Set<AssetRevaluation>()
        .AsNoTracking()
        .Where(x =>
            x.TenantId == tenantId &&
            x.CompanyId == companyId &&
            x.AccountingBookId == accountingBookId &&
            x.FixedAssetId == fixedAssetId &&
            x.RevaluationDate <= throughDate &&
            x.PostedAtUtc != null &&
            x.PostedAtUtc <= endOfDateUtc &&
            (x.Status == AssetRevaluationStatus.Posted ||
             (x.Status == AssetRevaluationStatus.Reversed &&
              x.ReversedAtUtc.HasValue &&
              x.ReversedAtUtc > endOfDateUtc)))
        .OrderBy(x => x.RevaluationDate)
        .ThenBy(x => x.CreatedAtUtc)
        .ThenBy(x => x.Id)
        .ToListAsync(cancellationToken);
}

    public async Task AddAsync(
        AssetRevaluation revaluation,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<AssetRevaluation>()
            .AddAsync(revaluation, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

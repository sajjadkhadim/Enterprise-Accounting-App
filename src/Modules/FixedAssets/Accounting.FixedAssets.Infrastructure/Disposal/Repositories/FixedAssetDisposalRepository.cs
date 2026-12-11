using Accounting.FixedAssets.Domain.Disposal.Entities;
using Accounting.FixedAssets.Domain.Disposal.Enums;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Disposal.Repositories;

public sealed class FixedAssetDisposalRepository : IFixedAssetDisposalRepository
{
    private readonly AppDbContext _context;

    public FixedAssetDisposalRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetDisposal?> GetByIdAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId, Guid disposalId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposal>().FirstOrDefaultAsync(
            x => x.Id == disposalId &&
                 x.TenantId == tenantId &&
                 x.CompanyId == companyId &&
                 x.AccountingBookId == accountingBookId,
            cancellationToken);
    }

    public Task<bool> HasPostedDisposalsAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposal>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.FixedAssetId == fixedAssetId &&
                     x.DisposalDate > date &&
                     x.PostedAtUtc != null,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetDisposal>> GetAllAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetDisposal>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId)
            .OrderByDescending(x => x.DisposalDate)
            .ThenByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalPostedDisposalPercentageAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    Guid fixedAssetId,
    CancellationToken cancellationToken = default)
    {
        var percentages = await _context.Set<FixedAssetDisposal>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.Status == AssetDisposalStatus.Posted)
            .Select(x => x.DisposalPercentage)
            .ToListAsync(cancellationToken);

        decimal remainingFactor = 1m;

        foreach (var percentage in percentages)
            remainingFactor *= 1m - (percentage / 100m);

        return decimal.Round((1m - remainingFactor) * 100m, 2);
    }

    public Task<bool> HasOutstandingDisposalAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposal>()
            .AsNoTracking()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.FixedAssetId == fixedAssetId &&
                     (x.Status == AssetDisposalStatus.Draft ||
                      x.Status == AssetDisposalStatus.Submitted ||
                      x.Status == AssetDisposalStatus.Approved),
                cancellationToken);
    }

    public Task AddAsync(
        FixedAssetDisposal disposal,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetDisposal>().AddAsync(disposal, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
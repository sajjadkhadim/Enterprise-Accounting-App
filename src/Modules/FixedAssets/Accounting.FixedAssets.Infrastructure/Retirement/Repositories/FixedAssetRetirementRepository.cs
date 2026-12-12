
using Accounting.FixedAssets.Domain.Retirement.Entities;
using Accounting.FixedAssets.Domain.Retirement.Enums;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Retirement.Repositories;

public sealed class FixedAssetRetirementRepository : IFixedAssetRetirementRepository
{
    private readonly AppDbContext _context;

    public FixedAssetRetirementRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetRetirement?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetRetirement>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == retirementId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetRetirement>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetRetirement>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId)
            .OrderByDescending(x => x.RetirementDate)
            .ThenByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasActiveRetirementAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetRetirement>()
            .AsNoTracking()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                (x.Status == AssetRetirementStatus.Draft ||
                 x.Status == AssetRetirementStatus.Submitted ||
                 x.Status == AssetRetirementStatus.Approved),
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetRetirement retirement,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetRetirement>()
            .AddAsync(retirement, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

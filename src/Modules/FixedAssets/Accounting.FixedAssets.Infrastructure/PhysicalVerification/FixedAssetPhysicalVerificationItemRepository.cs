using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.PhysicalVerification.Repositories;

public sealed class FixedAssetPhysicalVerificationItemRepository
    : IFixedAssetPhysicalVerificationItemRepository
{
    private readonly AppDbContext _context;

    public FixedAssetPhysicalVerificationItemRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetPhysicalVerificationItem?> GetByIdAsync(
        Guid tenantId,
        Guid verificationId,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetPhysicalVerificationItem>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.VerificationId == verificationId &&
                x.Id == itemId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetPhysicalVerificationItem>>
        GetByVerificationAsync(
            Guid tenantId,
            Guid verificationId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetPhysicalVerificationItem>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.VerificationId == verificationId)
            .OrderBy(x => x.AssetCode)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsForAssetAsync(
        Guid tenantId,
        Guid verificationId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetPhysicalVerificationItem>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.VerificationId == verificationId &&
                x.FixedAssetId == fixedAssetId,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetPhysicalVerificationItem item,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetPhysicalVerificationItem>()
            .AddAsync(item, cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<FixedAssetPhysicalVerificationItem> items,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetPhysicalVerificationItem>()
            .AddRangeAsync(items, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
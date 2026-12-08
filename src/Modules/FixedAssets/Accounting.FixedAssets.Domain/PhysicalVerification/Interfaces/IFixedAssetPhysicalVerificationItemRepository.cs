using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;

namespace Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

public interface IFixedAssetPhysicalVerificationItemRepository
{
    Task<FixedAssetPhysicalVerificationItem?> GetByIdAsync(
        Guid tenantId,
        Guid verificationId,
        Guid itemId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetPhysicalVerificationItem>> GetByVerificationAsync(
        Guid tenantId,
        Guid verificationId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsForAssetAsync(
        Guid tenantId,
        Guid verificationId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetPhysicalVerificationItem item,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IEnumerable<FixedAssetPhysicalVerificationItem> items,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
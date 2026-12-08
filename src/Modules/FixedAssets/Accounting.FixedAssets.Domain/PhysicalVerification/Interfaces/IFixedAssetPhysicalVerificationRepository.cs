using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;

namespace Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

public interface IFixedAssetPhysicalVerificationRepository
{
    Task<FixedAssetPhysicalVerification?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetPhysicalVerification?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByReferenceNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string referenceNumber,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetPhysicalVerification verification,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
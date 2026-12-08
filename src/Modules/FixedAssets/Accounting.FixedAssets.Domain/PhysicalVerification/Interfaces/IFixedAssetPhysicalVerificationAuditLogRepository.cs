using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;

namespace Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

public interface IFixedAssetPhysicalVerificationAuditLogRepository
{
    Task AddAsync(
        FixedAssetPhysicalVerificationAuditLog auditLog,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetPhysicalVerificationAuditLog>> GetByVerificationAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        CancellationToken cancellationToken = default);
}
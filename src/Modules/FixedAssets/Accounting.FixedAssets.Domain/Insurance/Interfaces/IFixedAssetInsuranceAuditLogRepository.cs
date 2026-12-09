
using Accounting.FixedAssets.Domain.Insurance.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Interfaces;

public interface IFixedAssetInsuranceAuditLogRepository
{
    Task AddAsync(
        FixedAssetInsuranceAuditLog auditLog,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsuranceAuditLog>> GetByPolicyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsuranceAuditLog>> GetByClaimAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid claimId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsuranceAuditLog>> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);
}

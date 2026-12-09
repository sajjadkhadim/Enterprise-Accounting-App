
using Accounting.FixedAssets.Domain.Insurance.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Interfaces;

public interface IFixedAssetInsurancePolicyRepository
{
    Task<FixedAssetInsurancePolicy?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetInsurancePolicy?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByPolicyNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string policyNumber,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsurancePolicy>> GetExpiredActivePoliciesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly currentDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsurancePolicy>> GetByStatusAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Accounting.FixedAssets.Domain.Insurance.Enums.InsurancePolicyStatus status,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsurancePolicy>> GetExpiringPoliciesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetInsurancePolicy policy,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

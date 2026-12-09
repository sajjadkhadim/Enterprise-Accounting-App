
using Accounting.FixedAssets.Domain.Insurance.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Interfaces;

public interface IFixedAssetInsuranceCoverageRepository
{
    Task<FixedAssetInsuranceCoverage?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid coverageId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsuranceCoverage>> GetByPolicyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetInsuranceCoverage?> GetByPolicyAndAssetAsync(
        Guid tenantId,
        Guid policyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);


    Task<IReadOnlyList<FixedAssetInsuranceCoverage>> GetByAccountingBookAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            CancellationToken cancellationToken = default);

    Task<bool> ExistsForAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetInsuranceCoverage coverage,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IEnumerable<FixedAssetInsuranceCoverage> coverages,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(
        FixedAssetInsuranceCoverage coverage,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

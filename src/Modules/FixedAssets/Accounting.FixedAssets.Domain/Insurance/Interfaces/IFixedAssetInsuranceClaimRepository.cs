
using Accounting.FixedAssets.Domain.Insurance.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Interfaces;

public interface IFixedAssetInsuranceClaimRepository
{
    Task<FixedAssetInsuranceClaim?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid claimId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetInsuranceClaim?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid claimId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsuranceClaim>> GetByPolicyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsuranceClaim>> GetByAccountingBookAndDateRangeAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default);

    Task<bool> ExistsByClaimNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string claimNumber,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetInsuranceClaim claim,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

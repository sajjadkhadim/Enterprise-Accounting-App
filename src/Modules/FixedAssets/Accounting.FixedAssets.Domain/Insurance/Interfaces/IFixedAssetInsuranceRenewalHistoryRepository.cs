using Accounting.FixedAssets.Domain.Insurance.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Interfaces;

public interface IFixedAssetInsuranceRenewalHistoryRepository
{
    Task<IReadOnlyList<FixedAssetInsuranceRenewalHistory>>
        GetByOriginalPolicyAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid originalPolicyId,
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsuranceRenewalHistory>>
        GetByRenewedPolicyAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid renewedPolicyId,
            CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetInsuranceRenewalHistory history,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

using Accounting.FixedAssets.Domain.Insurance.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Interfaces;

public interface IFixedAssetInsurancePremiumPaymentRepository
{
    Task<FixedAssetInsurancePremiumPayment?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid paymentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsurancePremiumPayment>> GetByPolicyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsurancePremiumPayment>> GetByAccountingBookAndDateRangeAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetInsurancePremiumPayment payment,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

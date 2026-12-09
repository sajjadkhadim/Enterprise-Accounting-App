
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class GetInsuranceExpiryReportService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;

    public GetInsuranceExpiryReportService(
        IFixedAssetInsurancePolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }

    public Task<IReadOnlyList<FixedAssetInsurancePolicy>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book IDs are required.");
        }

        if (toDate < fromDate)
            throw new ArgumentException(
                "End date cannot be earlier than start date.");

        return _policyRepository.GetExpiringPoliciesAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);
    }
}

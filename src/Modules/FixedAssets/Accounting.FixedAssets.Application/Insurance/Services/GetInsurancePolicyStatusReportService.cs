
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class GetInsurancePolicyStatusReportService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;

    public GetInsurancePolicyStatusReportService(
        IFixedAssetInsurancePolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }

    public Task<IReadOnlyList<FixedAssetInsurancePolicy>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        InsurancePolicyStatus status,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book IDs are required.");
        }

        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        return _policyRepository.GetByStatusAsync(
            tenantId,
            companyId,
            accountingBookId,
            status,
            cancellationToken);
    }
}

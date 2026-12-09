
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class GetInsuranceCoverageReportService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceCoverageRepository _coverageRepository;

    public GetInsuranceCoverageReportService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceCoverageRepository coverageRepository)
    {
        _policyRepository = policyRepository;
        _coverageRepository = coverageRepository;
    }

    public async Task<IReadOnlyList<InsuranceCoverageReportItem>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID cannot be empty.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID cannot be empty.", nameof(accountingBookId));

        var policies = await _policyRepository.GetByStatusAsync(
            tenantId,
            companyId,
            accountingBookId,
            Domain.Insurance.Enums.InsurancePolicyStatus.Active,
            cancellationToken);

        var result = new List<InsuranceCoverageReportItem>();

        foreach (var policy in policies)
        {
            var coverages = await _coverageRepository.GetByPolicyAsync(
                tenantId,
                companyId,
                accountingBookId,
                policy.Id,
                cancellationToken);

            var totalInsuredValue = coverages.Sum(x => x.InsuredValue);

            result.Add(new InsuranceCoverageReportItem(
                policy.Id,
                policy.PolicyNumber,
                policy.InsurerName,
                policy.CoverageType,
                policy.CurrencyCode,
                policy.CoverageAmount,
                coverages.Count,
                totalInsuredValue,
                policy.CoverageAmount - totalInsuredValue,
                policy.PolicyStartDate,
                policy.PolicyEndDate));
        }

        return result;
    }
}

public sealed record InsuranceCoverageReportItem(
    Guid PolicyId,
    string PolicyNumber,
    string InsurerName,
    object CoverageType,
    string CurrencyCode,
    decimal PolicyCoverageLimit,
    int InsuredAssetCount,
    decimal TotalInsuredValue,
    decimal RemainingCoverage,
    DateOnly PolicyStartDate,
    DateOnly PolicyEndDate);

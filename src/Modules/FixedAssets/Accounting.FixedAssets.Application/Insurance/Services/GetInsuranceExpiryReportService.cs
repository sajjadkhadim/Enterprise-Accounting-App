
using Accounting.FixedAssets.Application.Insurance.DTOs;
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

    public async Task<InsurancePolicyExpiryDashboardDto> GetDashboardAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    DateOnly asOfDate,
    CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book IDs are required.");
        }

        var activePolicies = await _policyRepository.GetByStatusAsync(
            tenantId, companyId, accountingBookId,
            Domain.Insurance.Enums.InsurancePolicyStatus.Active,
            cancellationToken);

        var expiredPolicies = await _policyRepository.GetExpiredActivePoliciesAsync(
            tenantId, companyId, accountingBookId,
            asOfDate, cancellationToken);

        var expiring30 = await _policyRepository.GetExpiringPoliciesAsync(
            tenantId, companyId, accountingBookId,
            asOfDate, asOfDate.AddDays(30), cancellationToken);

        var expiring60 = await _policyRepository.GetExpiringPoliciesAsync(
            tenantId, companyId, accountingBookId,
            asOfDate, asOfDate.AddDays(60), cancellationToken);

        var expiring90 = await _policyRepository.GetExpiringPoliciesAsync(
            tenantId, companyId, accountingBookId,
            asOfDate, asOfDate.AddDays(90), cancellationToken);

        var coverageByCurrency = expiring90
            .GroupBy(x => x.CurrencyCode)
            .Select(g => new InsuranceCoverageByCurrencyDto(
                g.Key, g.Sum(x => x.CoverageAmount)))
            .ToList();

        var insurerSummaries = expiring90
            .GroupBy(x => new { x.InsurerName, x.CurrencyCode })
            .Select(g => new InsuranceExpiryByInsurerDto(
                g.Key.InsurerName,
                g.Count(),
                g.Sum(x => x.CoverageAmount),
                g.Key.CurrencyCode))
            .ToList();

        return new InsurancePolicyExpiryDashboardDto(
            asOfDate,
            activePolicies.Count,
            expiring30.Count,
            expiring60.Count,
            expiring90.Count,
            expiredPolicies.Count,
            coverageByCurrency,
            insurerSummaries);
    }
}

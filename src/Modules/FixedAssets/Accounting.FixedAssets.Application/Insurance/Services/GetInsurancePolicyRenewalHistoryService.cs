using Accounting.FixedAssets.Application.Insurance.DTOs;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class GetInsurancePolicyRenewalHistoryService
{
    private readonly IFixedAssetInsuranceRenewalHistoryRepository _repository;

    public GetInsurancePolicyRenewalHistoryService(
        IFixedAssetInsuranceRenewalHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<InsurancePolicyRenewalHistoryDto>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            policyId == Guid.Empty)
        {
            throw new ArgumentException("Required identifiers cannot be empty.");
        }

        var history = await _repository.GetByOriginalPolicyAsync(
            tenantId,
            companyId,
            accountingBookId,
            policyId,
            cancellationToken);

        return history.Select(x => new InsurancePolicyRenewalHistoryDto(
            x.Id,
            x.OriginalPolicyId,
            x.OriginalPolicyNumber,
            x.RenewedPolicyId,
            x.RenewedPolicyNumber,
            x.OriginalStartDate,
            x.OriginalEndDate,
            x.RenewedStartDate,
            x.RenewedEndDate,
            x.PreviousCoverageAmount,
            x.NewCoverageAmount,
            x.NewCoverageAmount - x.PreviousCoverageAmount,
            x.PreviousPremiumAmount,
            x.NewPremiumAmount,
            x.NewPremiumAmount - x.PreviousPremiumAmount,
            x.CurrencyCode,
            x.RenewedByUserId,
            x.RenewedAtUtc))
            .ToList();
    }
}
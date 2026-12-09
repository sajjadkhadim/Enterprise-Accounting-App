
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class CreateInsuranceClaimService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceCoverageRepository _coverageRepository;
    private readonly IFixedAssetInsuranceClaimRepository _claimRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInsuranceClaimService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceCoverageRepository coverageRepository,
        IFixedAssetInsuranceClaimRepository claimRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _coverageRepository = coverageRepository;
        _claimRepository = claimRepository;
        _auditRepository = auditRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        Guid fixedAssetId,
        Guid userId,
        string claimNumber,
        DateOnly incidentDate,
        DateOnly claimDate,
        string incidentDescription,
        decimal claimedAmount,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        var normalizedClaimNumber = claimNumber.Trim().ToUpperInvariant();

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var policy = await _policyRepository.GetForUpdateAsync(
                    tenantId, companyId, accountingBookId, policyId, ct);

                if (policy is null)
                    throw new InvalidOperationException("Insurance policy was not found.");

                if (policy.Status != InsurancePolicyStatus.Active)
                    throw new InvalidOperationException(
                        "Claims can only be created against active policies.");

                if (incidentDate < policy.PolicyStartDate ||
                    incidentDate > policy.PolicyEndDate)
                {
                    throw new InvalidOperationException(
                        "The incident date is outside the policy coverage period.");
                }

                if (claimDate < incidentDate)
                    throw new InvalidOperationException(
                        "Claim date cannot be earlier than the incident date.");

                var coverage = await _coverageRepository.GetByPolicyAndAssetAsync(
                    tenantId, policyId, fixedAssetId, ct);

                if (coverage is null)
                    throw new InvalidOperationException(
                        "The asset is not covered by this insurance policy.");

                if (claimedAmount > coverage.InsuredValue)
                    throw new InvalidOperationException(
                        "Claimed amount cannot exceed the insured value.");

                if (await _claimRepository.ExistsByClaimNumberAsync(
                    tenantId, companyId, accountingBookId,
                    normalizedClaimNumber, ct))
                {
                    throw new InvalidOperationException(
                        "A claim with this claim number already exists.");
                }

                var claim = new FixedAssetInsuranceClaim(
                    tenantId,
                    companyId,
                    accountingBookId,
                    policyId,
                    fixedAssetId,
                    normalizedClaimNumber,
                    incidentDate,
                    claimDate,
                    incidentDescription,
                    claimedAmount);

                await _claimRepository.AddAsync(claim, ct);

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policyId,
                        null,
                        claim.Id,
                        InsuranceAuditAction.ClaimCreated,
                        null,
                        claim.ClaimNumber,
                        $"Insurance claim {claim.ClaimNumber} was created.",
                        userId),
                    ct);

                await _claimRepository.SaveChangesAsync(ct);

                return claim.Id;
            },
            cancellationToken);
    }
}

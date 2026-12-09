
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class CreateInsurancePolicyService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInsurancePolicyService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _auditRepository = auditRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        string policyNumber,
        string insurerName,
        string? insurerContact,
        InsuranceCoverageType coverageType,
        DateOnly policyStartDate,
        DateOnly policyEndDate,
        decimal coverageAmount,
        decimal premiumAmount,
        string currencyCode,
        string? description,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        var normalizedPolicyNumber = policyNumber.Trim().ToUpperInvariant();

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var exists = await _policyRepository.ExistsByPolicyNumberAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    normalizedPolicyNumber,
                    cancellationToken);

                if (exists)
                    throw new InvalidOperationException(
                        "An insurance policy with this policy number already exists.");

                var policy = new FixedAssetInsurancePolicy(
                    tenantId,
                    companyId,
                    accountingBookId,
                    normalizedPolicyNumber,
                    insurerName,
                    insurerContact,
                    coverageType,
                    policyStartDate,
                    policyEndDate,
                    coverageAmount,
                    premiumAmount,
                    currencyCode,
                    description);

                await _policyRepository.AddAsync(policy, cancellationToken);

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policy.Id,
                        null,
                        null,
                        InsuranceAuditAction.PolicyCreated,
                        null,
                        policy.PolicyNumber,
                        $"Insurance policy {policy.PolicyNumber} was created.",
                        userId),
                    cancellationToken);

                await _policyRepository.SaveChangesAsync(cancellationToken);

                return policy.Id;
            },
            cancellationToken);
    }
}

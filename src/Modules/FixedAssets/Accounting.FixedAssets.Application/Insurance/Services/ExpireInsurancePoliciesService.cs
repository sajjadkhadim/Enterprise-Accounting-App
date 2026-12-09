
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class ExpireInsurancePoliciesService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ExpireInsurancePoliciesService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _auditRepository = auditRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        DateOnly currentDate,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                // The repository query is added in the next step.
                var expiredPolicies = await _policyRepository.GetExpiredActivePoliciesAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    currentDate,
                    ct);

                foreach (var policy in expiredPolicies)
                {
                    var previousStatus = policy.Status.ToString();

                    policy.MarkAsExpired(currentDate);

                    await _auditRepository.AddAsync(
                        new FixedAssetInsuranceAuditLog(
                            tenantId,
                            companyId,
                            accountingBookId,
                            policy.Id,
                            null,
                            null,
                            InsuranceAuditAction.PolicyExpired,
                            previousStatus,
                            policy.Status.ToString(),
                            $"Insurance policy {policy.PolicyNumber} expired.",
                            userId),
                        ct);
                }

                await _policyRepository.SaveChangesAsync(ct);

                return expiredPolicies.Count;
            },
            cancellationToken);
    }
}

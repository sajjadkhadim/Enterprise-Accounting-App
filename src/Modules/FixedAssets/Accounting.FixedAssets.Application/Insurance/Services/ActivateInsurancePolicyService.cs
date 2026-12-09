
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class ActivateInsurancePolicyService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivateInsurancePolicyService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _auditRepository = auditRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var policy = await _policyRepository.GetForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    policyId,
                    ct);

                if (policy is null)
                    throw new InvalidOperationException("Insurance policy was not found.");

                var previousStatus = policy.Status.ToString();

                policy.Activate();

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policy.Id,
                        null,
                        null,
                        InsuranceAuditAction.PolicyActivated,
                        previousStatus,
                        policy.Status.ToString(),
                        $"Insurance policy {policy.PolicyNumber} was activated.",
                        userId),
                    ct);

                await _policyRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}

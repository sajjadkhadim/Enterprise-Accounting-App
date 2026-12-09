
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class CancelInsurancePolicyService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelInsurancePolicyService(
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
                    tenantId, companyId, accountingBookId, policyId, ct);

                if (policy is null)
                    throw new InvalidOperationException("Insurance policy was not found.");

                var previousStatus = policy.Status.ToString();

                policy.Cancel();

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policy.Id,
                        null,
                        null,
                        InsuranceAuditAction.PolicyCancelled,
                        previousStatus,
                        policy.Status.ToString(),
                        $"Insurance policy {policy.PolicyNumber} was cancelled.",
                        userId),
                    ct);

                await _policyRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}

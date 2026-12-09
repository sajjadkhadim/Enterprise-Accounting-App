
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class RenewInsurancePolicyService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceCoverageRepository _coverageRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IFixedAssetInsuranceRenewalHistoryRepository _renewalHistoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RenewInsurancePolicyService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceCoverageRepository coverageRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IFixedAssetInsuranceRenewalHistoryRepository renewalHistoryRepository,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _coverageRepository = coverageRepository;
        _auditRepository = auditRepository;
        _renewalHistoryRepository = renewalHistoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid originalPolicyId,
        string newPolicyNumber,
        DateOnly newStartDate,
        DateOnly newEndDate,
        decimal newCoverageAmount,
        decimal newPremiumAmount,
        Guid performedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            originalPolicyId == Guid.Empty ||
            performedByUserId == Guid.Empty)
            throw new ArgumentException("Required identifiers cannot be empty.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var original = await _policyRepository.GetForUpdateAsync(
                tenantId, companyId, accountingBookId, originalPolicyId, ct);

            if (original is null)
                throw new InvalidOperationException("Original insurance policy was not found.");

            if (original.Status is not (InsurancePolicyStatus.Active or InsurancePolicyStatus.Expired))
                throw new InvalidOperationException("Only active or expired policies can be renewed.");

            if (newStartDate <= original.PolicyEndDate)
                throw new InvalidOperationException(
                    "Renewal policy must start after the original policy end date.");

            if (newEndDate < newStartDate)
                throw new ArgumentException(
                    "Renewal policy end date cannot precede its start date.");

            if (await _policyRepository.ExistsByPolicyNumberAsync(
                    tenantId, companyId, accountingBookId, newPolicyNumber, ct))
                throw new InvalidOperationException("Policy number already exists.");

            var originalCoverages = await _coverageRepository.GetByPolicyAsync(
                tenantId, companyId, accountingBookId, originalPolicyId, ct);

            var newPolicy = new FixedAssetInsurancePolicy(
                tenantId,
                companyId,
                accountingBookId,
                newPolicyNumber,
                original.InsurerName,
                original.InsurerContact,
                original.CoverageType,
                newStartDate,
                newEndDate,
                newCoverageAmount,
                newPremiumAmount,
                original.CurrencyCode,
                original.Description);

            await _policyRepository.AddAsync(newPolicy, ct);

            foreach (var coverage in originalCoverages)
            {
                var newCoverage = new FixedAssetInsuranceCoverage(
                    tenantId,
                    companyId,
                    accountingBookId,
                    newPolicy.Id,
                    coverage.FixedAssetId,
                    coverage.InsuredValue);

                await _coverageRepository.AddAsync(newCoverage, ct);
            }

            var previousStatus = original.Status.ToString();
            original.MarkAsRenewed();

            var renewalHistory = new FixedAssetInsuranceRenewalHistory(
                tenantId,
                companyId,
                accountingBookId,
                original.Id,
                newPolicy.Id,
                original.PolicyNumber,
                newPolicy.PolicyNumber,
                original.PolicyStartDate,
                original.PolicyEndDate,
                newPolicy.PolicyStartDate,
                newPolicy.PolicyEndDate,
                original.CoverageAmount,
                newPolicy.CoverageAmount,
                original.PremiumAmount,
                newPolicy.PremiumAmount,
                original.CurrencyCode,
                performedByUserId);

            await _renewalHistoryRepository.AddAsync(renewalHistory, ct);

            await _auditRepository.AddAsync(
                new FixedAssetInsuranceAuditLog(
                    tenantId,
                    companyId,
                    accountingBookId,
                    original.Id,
                    null,
                    null,
                    InsuranceAuditAction.PolicyRenewed,
                    previousStatus,
                    InsurancePolicyStatus.Renewed.ToString(),
                    $"Insurance policy {original.PolicyNumber} was renewed as {newPolicy.PolicyNumber}, carrying forward {originalCoverages.Count} asset coverages.",
                    performedByUserId),
                ct);

            await _auditRepository.AddAsync(
                new FixedAssetInsuranceAuditLog(
                    tenantId,
                    companyId,
                    accountingBookId,
                    newPolicy.Id,
                    null,
                    null,
                    InsuranceAuditAction.PolicyCreated,
                    null,
                    newPolicy.PolicyNumber,
                    $"Renewal policy {newPolicy.PolicyNumber} was created with {originalCoverages.Count} carried-forward asset coverages.",
                    performedByUserId),
                ct);

            await _policyRepository.SaveChangesAsync(ct);

            return newPolicy.Id;
        }, cancellationToken);
    }
}

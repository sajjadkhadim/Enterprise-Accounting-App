
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class UpdateInsuranceAssetCoverageService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceCoverageRepository _coverageRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInsuranceAssetCoverageService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceCoverageRepository coverageRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _coverageRepository = coverageRepository;
        _auditRepository = auditRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        Guid coverageId,
        Guid userId,
        decimal newInsuredValue,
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

                if (policy.Status != InsurancePolicyStatus.Active)
                    throw new InvalidOperationException(
                        "Coverage can only be updated on an active policy.");

                var coverage = await _coverageRepository.GetByIdAsync(
                    tenantId, companyId, accountingBookId, coverageId, ct);

                if (coverage is null || coverage.InsurancePolicyId != policyId)
                    throw new InvalidOperationException("Asset coverage was not found.");

                var previousValue = coverage.InsuredValue;

                coverage.UpdateInsuredValue(newInsuredValue);

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policyId,
                        coverage.Id,
                        null,
                        InsuranceAuditAction.AssetCoverageUpdated,
                        previousValue.ToString("0.00"),
                        coverage.InsuredValue.ToString("0.00"),
                        $"Insured value updated for asset {coverage.FixedAssetId}.",
                        userId),
                    ct);

                await _coverageRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}

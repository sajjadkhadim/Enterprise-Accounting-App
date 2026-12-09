
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class RemoveInsuranceAssetCoverageService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceCoverageRepository _coverageRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveInsuranceAssetCoverageService(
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
                        "Coverage can only be removed from an active policy.");

                var coverage = await _coverageRepository.GetByIdAsync(
                    tenantId, companyId, accountingBookId, coverageId, ct);

                if (coverage is null || coverage.InsurancePolicyId != policyId)
                    throw new InvalidOperationException("Asset coverage was not found.");

                await _auditRepository.AddAsync(
                    new Accounting.FixedAssets.Domain.Insurance.Entities.FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policyId,
                        coverage.Id,
                        null,
                        InsuranceAuditAction.AssetCoverageRemoved,
                        coverage.InsuredValue.ToString("0.00"),
                        null,
                        $"Asset coverage for asset {coverage.FixedAssetId} was removed.",
                        userId),
                    ct);

                await _coverageRepository.RemoveAsync(coverage, ct);
                await _coverageRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}

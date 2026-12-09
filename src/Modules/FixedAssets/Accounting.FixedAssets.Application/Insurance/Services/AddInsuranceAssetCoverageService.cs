
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class AddInsuranceAssetCoverageService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceCoverageRepository _coverageRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddInsuranceAssetCoverageService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceCoverageRepository coverageRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IFixedAssetRepository assetRepository,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _coverageRepository = coverageRepository;
        _auditRepository = auditRepository;
        _assetRepository = assetRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        Guid fixedAssetId,
        Guid userId,
        decimal insuredValue,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var policy = await _policyRepository.GetForUpdateAsync(
                    tenantId, companyId, accountingBookId, policyId, ct);

                if (policy is null)
                    throw new InvalidOperationException("Insurance policy was not found.");

                if (policy.Status != InsurancePolicyStatus.Active)
                    throw new InvalidOperationException(
                        "Assets can only be added to active insurance policies.");

                var asset = await _assetRepository.GetByIdAsync(
                    tenantId, companyId, accountingBookId, fixedAssetId, ct);

                if (asset is null)
                    throw new InvalidOperationException("Fixed asset was not found.");

                if (await _coverageRepository.ExistsForAssetAsync(
                    tenantId, companyId, accountingBookId,
                    policyId, fixedAssetId, ct))
                {
                    throw new InvalidOperationException(
                        "This asset is already covered by this policy.");
                }

                var coverage = new FixedAssetInsuranceCoverage(
                    tenantId,
                    companyId,
                    accountingBookId,
                    policyId,
                    fixedAssetId,
                    insuredValue);

                await _coverageRepository.AddAsync(coverage, ct);

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policyId,
                        coverage.Id,
                        null,
                        InsuranceAuditAction.AssetCoverageAdded,
                        null,
                        insuredValue.ToString("0.00"),
                        $"Asset {asset.AssetCode} was added to policy {policy.PolicyNumber}.",
                        userId),
                    ct);

                await _coverageRepository.SaveChangesAsync(ct);

                return coverage.Id;
            },
            cancellationToken);
    }
}

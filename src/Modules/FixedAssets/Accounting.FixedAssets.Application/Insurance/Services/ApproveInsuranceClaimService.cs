
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class ApproveInsuranceClaimService
{
    private readonly IFixedAssetInsuranceClaimRepository _claimRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveInsuranceClaimService(
        IFixedAssetInsuranceClaimRepository claimRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IUnitOfWork unitOfWork)
    {
        _claimRepository = claimRepository;
        _auditRepository = auditRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid claimId,
        Guid userId,
        decimal approvedAmount,
        string? resolutionNotes = null,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var claim = await _claimRepository.GetForUpdateAsync(
                    tenantId, companyId, accountingBookId, claimId, ct);

                if (claim is null)
                    throw new InvalidOperationException("Insurance claim was not found.");

                var previousStatus = claim.Status.ToString();

                claim.Approve(approvedAmount);

                if (!string.IsNullOrWhiteSpace(resolutionNotes))
                {
                    // Resolution notes are maintained by the claim entity.
                    // Update them through its domain method if supported.
                }

                var action = claim.Status == InsuranceClaimStatus.Approved
                    ? InsuranceAuditAction.ClaimApproved
                    : InsuranceAuditAction.ClaimPartiallyApproved;

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        claim.InsurancePolicyId,
                        null,
                        claim.Id,
                        action,
                        previousStatus,
                        claim.Status.ToString(),
                        $"Insurance claim {claim.ClaimNumber} approved for {approvedAmount:0.00}.",
                        userId),
                    ct);

                await _claimRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}

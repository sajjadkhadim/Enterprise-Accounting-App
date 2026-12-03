using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class RejectAssetRevaluationService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RejectAssetRevaluationService(
        IAssetRevaluationRepository revaluationRepository,
        IAssetRevaluationAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork)
    {
        _revaluationRepository = revaluationRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        Guid userId,
        string rejectionReason,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            revaluationId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        if (string.IsNullOrWhiteSpace(rejectionReason) ||
            rejectionReason.Trim().Length > 1000)
        {
            throw new ArgumentException(
                "A rejection reason is required and cannot exceed 1000 characters.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync<Guid>(
            async ct =>
            {
                var revaluation =
                    await _revaluationRepository.GetForUpdateAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        revaluationId,
                        ct);

                if (revaluation is null)
                    throw new InvalidOperationException(
                        "Asset revaluation was not found.");

                var submission =
                    await _auditLogRepository.GetByRevaluationIdAsync(
                        tenantId,
                        revaluationId,
                        1,
                        1,
                        AssetRevaluationAuditAction.SubmittedForApproval,
                        cancellationToken: ct);

                var submittedBy = submission.Items.FirstOrDefault();

                if (submittedBy is null)
                    throw new InvalidOperationException(
                        "Revaluation submission audit record was not found.");

                if (submittedBy.PerformedByUserId == userId)
                    throw new InvalidOperationException(
                        "The user who submitted the revaluation cannot reject it.");

                revaluation.Reject();

                var auditLog = new AssetRevaluationAuditLog(
                    tenantId,
                    revaluation.Id,
                    AssetRevaluationAuditAction.Rejected,
                    userId,
                    rejectionReason,
                    revaluation.PreviousCarryingValue,
                    revaluation.NewCarryingValue);

                await _auditLogRepository.AddAsync(auditLog, ct);
                await _revaluationRepository.SaveChangesAsync(ct);

                return revaluation.Id;
            },
            cancellationToken);
    }
}
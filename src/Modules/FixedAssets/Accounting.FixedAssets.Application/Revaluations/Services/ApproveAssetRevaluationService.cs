using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class ApproveAssetRevaluationService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveAssetRevaluationService(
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
                        "The user who submitted the revaluation cannot approve it.");

                revaluation.Approve(userId);

                var auditLog = new AssetRevaluationAuditLog(
                    tenantId,
                    revaluation.Id,
                    AssetRevaluationAuditAction.Approved,
                    userId,
                    revaluation.Reason,
                    revaluation.PreviousCarryingValue,
                    revaluation.NewCarryingValue);

                await _auditLogRepository.AddAsync(auditLog, ct);
                await _revaluationRepository.SaveChangesAsync(ct);

                return revaluation.Id;
            },
            cancellationToken);
    }
}
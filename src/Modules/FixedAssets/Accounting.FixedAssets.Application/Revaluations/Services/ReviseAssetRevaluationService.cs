using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class ReviseAssetRevaluationService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReviseAssetRevaluationService(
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
        ReviseAssetRevaluationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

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

                var previousValue = revaluation.NewCarryingValue;

                revaluation.Revise(
                    request.Reason,
                    request.NewCarryingValue,
                    request.ValuationMethod,
                    request.ValuationReference);

                var auditLog = new AssetRevaluationAuditLog(
                    tenantId,
                    revaluation.Id,
                    AssetRevaluationAuditAction.Updated,
                    userId,
                    request.Reason,
                    previousValue,
                    request.NewCarryingValue);

                await _auditLogRepository.AddAsync(auditLog, ct);
                await _revaluationRepository.SaveChangesAsync(ct);

                return revaluation.Id;
            },
            cancellationToken);
    }
}
using Accounting.FixedAssets.Application.PhysicalVerification.DTOs;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

namespace Accounting.FixedAssets.Application.PhysicalVerification.Services;

public sealed class GetFixedAssetPhysicalVerificationAuditHistoryService
{
    private readonly IFixedAssetPhysicalVerificationRepository _verificationRepository;
    private readonly IFixedAssetPhysicalVerificationAuditLogRepository _auditRepository;

    public GetFixedAssetPhysicalVerificationAuditHistoryService(
        IFixedAssetPhysicalVerificationRepository verificationRepository,
        IFixedAssetPhysicalVerificationAuditLogRepository auditRepository)
    {
        _verificationRepository = verificationRepository;
        _auditRepository = auditRepository;
    }

    public async Task<IReadOnlyList<FixedAssetPhysicalVerificationAuditLogResponse>>
        ExecuteAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid verificationId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            verificationId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        var verification = await _verificationRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            verificationId,
            cancellationToken);

        if (verification is null)
            throw new KeyNotFoundException("Physical verification campaign not found.");

        var logs = await _auditRepository.GetByVerificationAsync(
            tenantId,
            companyId,
            accountingBookId,
            verificationId,
            cancellationToken);

        return logs.Select(log =>
            new FixedAssetPhysicalVerificationAuditLogResponse(
                log.Id,
                log.VerificationId,
                log.VerificationItemId,
                log.Action,
                log.PreviousValue,
                log.NewValue,
                log.Description,
                log.PerformedByUserId,
                log.PerformedAtUtc))
            .ToList();
    }
}
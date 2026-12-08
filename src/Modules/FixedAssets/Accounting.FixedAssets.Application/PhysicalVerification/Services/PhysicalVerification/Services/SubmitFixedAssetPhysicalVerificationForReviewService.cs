using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

namespace Accounting.FixedAssets.Application.PhysicalVerification.Services;

public sealed class SubmitFixedAssetPhysicalVerificationForReviewService
{
    private readonly IFixedAssetPhysicalVerificationRepository _verificationRepository;
    private readonly IFixedAssetPhysicalVerificationItemRepository _itemRepository;
    private readonly IFixedAssetPhysicalVerificationAuditLogRepository _auditRepository;

    public SubmitFixedAssetPhysicalVerificationForReviewService(
        IFixedAssetPhysicalVerificationRepository verificationRepository,
        IFixedAssetPhysicalVerificationItemRepository itemRepository,
        IFixedAssetPhysicalVerificationAuditLogRepository auditRepository)
    {
        _verificationRepository = verificationRepository;
        _itemRepository = itemRepository;
        _auditRepository = auditRepository;
    }

    public async Task<int> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            verificationId == Guid.Empty ||
            userId == Guid.Empty)
            throw new ArgumentException("All identifiers are required.");

        var verification = await _verificationRepository.GetByIdAsync(
            tenantId, companyId, accountingBookId, verificationId,
            cancellationToken);

        if (verification is null)
            throw new KeyNotFoundException("Physical verification campaign not found.");

        if (verification.Status != PhysicalVerificationStatus.InProgress)
            throw new InvalidOperationException(
                "Only campaigns in progress can be submitted for review.");

        var items = await _itemRepository.GetByVerificationAsync(
            tenantId, verificationId, cancellationToken);

        if (items.Count == 0 || items.Any(item => !item.VerifiedAtUtc.HasValue))
            throw new InvalidOperationException(
                "Every verification item must be inspected before submission.");

        verification.SubmitForReview();

        await _auditRepository.AddAsync(
            new FixedAssetPhysicalVerificationAuditLog(
                tenantId,
                companyId,
                accountingBookId,
                verificationId,
                null,
                PhysicalVerificationAuditAction.SubmittedForReview,
                PhysicalVerificationStatus.InProgress.ToString(),
                PhysicalVerificationStatus.PendingReview.ToString(),
                $"Campaign submitted for review with {items.Count} inspected items.",
                userId),
            cancellationToken);

        await _verificationRepository.SaveChangesAsync(cancellationToken);

        return items.Count;
    }
}
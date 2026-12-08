using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

namespace Accounting.FixedAssets.Application.PhysicalVerification.Services;

public sealed class CompleteFixedAssetPhysicalVerificationService
{
    private readonly IFixedAssetPhysicalVerificationRepository _verificationRepository;
    private readonly IFixedAssetPhysicalVerificationItemRepository _itemRepository;
    private readonly IFixedAssetPhysicalVerificationAuditLogRepository _auditRepository;

    public CompleteFixedAssetPhysicalVerificationService(
        IFixedAssetPhysicalVerificationRepository verificationRepository,
        IFixedAssetPhysicalVerificationItemRepository itemRepository,
        IFixedAssetPhysicalVerificationAuditLogRepository auditRepository)
    {
        _verificationRepository = verificationRepository;
        _itemRepository = itemRepository;
        _auditRepository = auditRepository;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        Guid reviewerUserId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            verificationId == Guid.Empty ||
            reviewerUserId == Guid.Empty)
            throw new ArgumentException("All identifiers are required.");

        var verification = await _verificationRepository.GetByIdAsync(
            tenantId, companyId, accountingBookId, verificationId,
            cancellationToken);

        if (verification is null)
            throw new KeyNotFoundException("Physical verification campaign not found.");

        if (verification.Status != PhysicalVerificationStatus.PendingReview)
            throw new InvalidOperationException(
                "Only campaigns pending review can be completed.");

        var items = await _itemRepository.GetByVerificationAsync(
            tenantId, verificationId, cancellationToken);

        if (items.Count == 0 || items.Any(item => !item.VerifiedAtUtc.HasValue))
            throw new InvalidOperationException(
                "All verification items must be inspected before completion.");

        verification.Complete(
            reviewerUserId,
            DateOnly.FromDateTime(DateTime.UtcNow));

        await _auditRepository.AddAsync(
            new FixedAssetPhysicalVerificationAuditLog(
                tenantId,
                companyId,
                accountingBookId,
                verificationId,
                null,
                PhysicalVerificationAuditAction.Completed,
                PhysicalVerificationStatus.PendingReview.ToString(),
                PhysicalVerificationStatus.Completed.ToString(),
                $"Campaign completed after reviewing {items.Count} inspection items.",
                reviewerUserId),
            cancellationToken);

        await _verificationRepository.SaveChangesAsync(cancellationToken);
    }
}
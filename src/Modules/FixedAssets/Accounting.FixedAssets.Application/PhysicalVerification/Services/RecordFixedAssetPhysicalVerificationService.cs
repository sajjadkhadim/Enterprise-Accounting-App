using Accounting.FixedAssets.Application.PhysicalVerification.DTOs;
using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

namespace Accounting.FixedAssets.Application.PhysicalVerification.Services;

public sealed class RecordFixedAssetPhysicalVerificationService
{
    private readonly IFixedAssetPhysicalVerificationRepository _verificationRepository;
    private readonly IFixedAssetPhysicalVerificationItemRepository _itemRepository;
    private readonly IFixedAssetPhysicalVerificationAuditLogRepository _auditRepository;

    public RecordFixedAssetPhysicalVerificationService(
        IFixedAssetPhysicalVerificationRepository verificationRepository,
        IFixedAssetPhysicalVerificationItemRepository itemRepository,
        IFixedAssetPhysicalVerificationAuditLogRepository auditRepository)
    {
        _verificationRepository = verificationRepository;
        _itemRepository = itemRepository;
        _auditRepository = auditRepository;
    }

    public async Task<FixedAssetPhysicalVerificationItemResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        Guid itemId,
        Guid userId,
        RecordFixedAssetPhysicalVerificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            verificationId == Guid.Empty ||
            itemId == Guid.Empty ||
            userId == Guid.Empty)
            throw new ArgumentException("All identifiers are required.");

        ArgumentNullException.ThrowIfNull(request);

        var verification = await _verificationRepository.GetByIdAsync(
            tenantId, companyId, accountingBookId, verificationId,
            cancellationToken);

        if (verification is null)
            throw new KeyNotFoundException("Physical verification campaign not found.");

        if (verification.Status != PhysicalVerificationStatus.InProgress)
            throw new InvalidOperationException(
                "Inspections can only be recorded for campaigns in progress.");

        var item = await _itemRepository.GetByIdAsync(
            tenantId, verificationId, itemId, cancellationToken);

        if (item is null)
            throw new KeyNotFoundException("Physical verification item not found.");

        var previousValue =
            $"Result={item.Result}; ActualLocation={item.ActualLocation}; " +
            $"ConditionNotes={item.ConditionNotes}; VerificationNotes={item.VerificationNotes}";

        item.RecordVerification(
            request.Result,
            userId,
            request.ActualLocation,
            request.ConditionNotes,
            request.VerificationNotes
            );

        var newValue =
            $"Result={item.Result}; ActualLocation={item.ActualLocation}; " +
            $"ConditionNotes={item.ConditionNotes}; VerificationNotes={item.VerificationNotes}";

        await _auditRepository.AddAsync(
            new FixedAssetPhysicalVerificationAuditLog(
                tenantId,
                companyId,
                accountingBookId,
                verificationId,
                item.Id,
                PhysicalVerificationAuditAction.ItemInspected,
                previousValue,
                newValue,
                $"Inspection recorded for asset {item.AssetCode}.",
                userId),
            cancellationToken);

        await _itemRepository.SaveChangesAsync(cancellationToken);

        return new FixedAssetPhysicalVerificationItemResponse(
            item.Id,
            item.VerificationId,
            item.FixedAssetId,
            item.AssetCode,
            item.AssetName,
            item.ExpectedLocation,
            item.ActualLocation,
            item.Result,
            item.ConditionNotes,
            item.VerificationNotes,
            item.VerifiedByUserId,
            item.VerifiedAtUtc);
    }
}
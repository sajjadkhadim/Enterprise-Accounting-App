using Accounting.FixedAssets.Application.PhysicalVerification.DTOs;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

namespace Accounting.FixedAssets.Application.PhysicalVerification.Services;

public sealed class GetFixedAssetPhysicalVerificationReportService
{
    private readonly IFixedAssetPhysicalVerificationRepository _verificationRepository;
    private readonly IFixedAssetPhysicalVerificationItemRepository _itemRepository;

    public GetFixedAssetPhysicalVerificationReportService(
        IFixedAssetPhysicalVerificationRepository verificationRepository,
        IFixedAssetPhysicalVerificationItemRepository itemRepository)
    {
        _verificationRepository = verificationRepository;
        _itemRepository = itemRepository;
    }

    public async Task<FixedAssetPhysicalVerificationReportResponse> ExecuteAsync(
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

        var items = await _itemRepository.GetByVerificationAsync(
            tenantId,
            verificationId,
            cancellationToken);

        var totalItems = items.Count;
        var totalRegisteredAssets = items.Count(x => x.FixedAssetId.HasValue);
        var verifiedAssets = items.Count(x =>
            x.Result == PhysicalVerificationResult.Verified);
        var missingAssets = items.Count(x =>
            x.Result == PhysicalVerificationResult.Missing);
        var damagedAssets = items.Count(x =>
            x.Result == PhysicalVerificationResult.Damaged);
        var locationMismatchAssets = items.Count(x =>
            x.Result == PhysicalVerificationResult.LocationMismatch);
        var pendingInspectionAssets = items.Count(x =>
            x.Result == PhysicalVerificationResult.PendingInspection);
        var unregisteredAssets = items.Count(x =>
            x.Result == PhysicalVerificationResult.NotInRegister);

        var inspectedItems = items.Count(x => x.VerifiedAtUtc.HasValue);

        var outstandingDiscrepancies =
            missingAssets +
            damagedAssets +
            locationMismatchAssets +
            unregisteredAssets +
            pendingInspectionAssets;

        var completionPercentage = totalItems == 0
            ? 0m
            : Math.Round(inspectedItems * 100m / totalItems, 2);

        var reportItems = items.Select(item =>
            new FixedAssetPhysicalVerificationReportItemResponse(
                item.Id,
                item.FixedAssetId,
                item.AssetCode,
                item.AssetName,
                item.ExpectedLocation,
                item.ActualLocation,
                item.Result,
                item.ConditionNotes,
                item.VerificationNotes,
                item.VerifiedByUserId,
                item.VerifiedAtUtc))
            .ToList();

        return new FixedAssetPhysicalVerificationReportResponse(
            verification.Id,
            verification.ReferenceNumber,
            verification.Name,
            verification.VerificationDate,
            verification.CompletionDate,
            verification.Status,
            totalRegisteredAssets,
            totalItems,
            verifiedAssets,
            missingAssets,
            damagedAssets,
            locationMismatchAssets,
            pendingInspectionAssets,
            unregisteredAssets,
            outstandingDiscrepancies,
            completionPercentage,
            reportItems);
    }
}
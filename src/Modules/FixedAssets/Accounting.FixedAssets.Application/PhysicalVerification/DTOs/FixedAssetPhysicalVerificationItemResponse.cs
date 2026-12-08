using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Application.PhysicalVerification.DTOs;

public sealed record FixedAssetPhysicalVerificationItemResponse(
    Guid Id,
    Guid VerificationId,
    Guid? FixedAssetId,
    string AssetCode,
    string AssetName,
    string? ExpectedLocation,
    string? ActualLocation,
    PhysicalVerificationResult Result,
    string? ConditionNotes,
    string? VerificationNotes,
    Guid? VerifiedByUserId,
    DateTime? VerifiedAtUtc);
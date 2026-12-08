using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Application.PhysicalVerification.DTOs;

public sealed record FixedAssetPhysicalVerificationReportItemResponse(
    Guid Id,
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
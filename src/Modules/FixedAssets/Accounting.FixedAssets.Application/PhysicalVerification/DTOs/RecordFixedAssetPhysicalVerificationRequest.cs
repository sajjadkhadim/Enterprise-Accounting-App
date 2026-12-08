using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Application.PhysicalVerification.DTOs;

public sealed record RecordFixedAssetPhysicalVerificationRequest(
    PhysicalVerificationResult Result,
    string? ActualLocation,
    string? ConditionNotes,
    string? VerificationNotes);
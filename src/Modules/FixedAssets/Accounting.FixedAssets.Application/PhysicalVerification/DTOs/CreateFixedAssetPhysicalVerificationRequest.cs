namespace Accounting.FixedAssets.Application.PhysicalVerification.DTOs;

public sealed record CreateFixedAssetPhysicalVerificationRequest(
    string ReferenceNumber,
    string Name,
    string? Description,
    DateOnly VerificationDate);
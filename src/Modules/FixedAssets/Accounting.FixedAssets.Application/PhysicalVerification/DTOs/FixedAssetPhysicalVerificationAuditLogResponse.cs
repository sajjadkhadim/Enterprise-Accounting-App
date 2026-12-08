using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Application.PhysicalVerification.DTOs;

public sealed record FixedAssetPhysicalVerificationAuditLogResponse(
    Guid Id,
    Guid VerificationId,
    Guid? VerificationItemId,
    PhysicalVerificationAuditAction Action,
    string? PreviousValue,
    string? NewValue,
    string? Description,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc);
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Application.PhysicalVerification.DTOs;

public sealed record FixedAssetPhysicalVerificationResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    string ReferenceNumber,
    string Name,
    string? Description,
    DateOnly VerificationDate,
    DateOnly? CompletionDate,
    PhysicalVerificationStatus Status,
    Guid CreatedByUserId,
    Guid? CompletedByUserId,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc);
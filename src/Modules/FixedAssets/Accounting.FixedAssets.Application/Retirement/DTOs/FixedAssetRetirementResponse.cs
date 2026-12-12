using Accounting.FixedAssets.Domain.Retirement.Enums;

namespace Accounting.FixedAssets.Application.Retirement.DTOs;

public sealed record FixedAssetRetirementResponse(
    Guid Id,
    Guid FixedAssetId,
    AssetRetirementReason Reason,
    DateOnly RetirementDate,
    string Description,
    decimal DecommissioningCost,
    string CurrencyCode,
    string? EvidenceReference,
    string? EvidenceFileName,
    AssetRetirementStatus Status,
    string? RejectionReason,
    DateTime CreatedAtUtc,
    DateTime? SubmittedAtUtc,
    DateTime? ApprovedAtUtc,
    DateTime? RejectedAtUtc,
    DateTime? CompletedAtUtc,
    Guid? CompletedByUserId);
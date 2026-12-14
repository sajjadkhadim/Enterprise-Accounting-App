
using Accounting.FixedAssets.Domain.Impairment.Enums;

namespace Accounting.FixedAssets.Application.Impairment.DTOs;

public sealed record FixedAssetImpairmentResponse(
    Guid Id,
    Guid FixedAssetId,
    AssetImpairmentType ImpairmentType,
    DateOnly AssessmentDate,
    decimal CarryingAmountBefore,
    decimal RecoverableAmount,
    decimal ImpairmentAmount,
    string CurrencyCode,
    string? Description,
    AssetImpairmentStatus Status,
    Guid? JournalEntryId,
    string? RejectionReason,
    DateTime CreatedAtUtc,
    DateTime? SubmittedAtUtc,
    DateTime? ApprovedAtUtc,
    DateTime? RejectedAtUtc,
    DateTime? PostedAtUtc);

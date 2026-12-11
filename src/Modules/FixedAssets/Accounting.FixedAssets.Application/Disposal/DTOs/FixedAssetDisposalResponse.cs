using Accounting.FixedAssets.Domain.Disposal.Enums;

namespace Accounting.FixedAssets.Application.Disposal.DTOs;

public sealed record FixedAssetDisposalResponse(
    Guid Id,
    Guid FixedAssetId,
    AssetDisposalMethod DisposalMethod,
    AssetDisposalScope DisposalScope,
    decimal DisposalPercentage,
    DateOnly DisposalDate,
    decimal OriginalCost,
    decimal AccumulatedDepreciation,
    decimal AccumulatedImpairment,
    decimal RevaluationAdjustment,
    decimal NetBookValue,
    decimal DisposalProceeds,
    decimal DisposalCosts,
    decimal GainOrLoss,
    string CurrencyCode,
    string? Description,
    Guid? JournalEntryId,
    AssetDisposalStatus Status,
    string? RejectionReason,
    DateTime CreatedAtUtc,
    DateTime? SubmittedAtUtc,
    DateTime? ApprovedAtUtc,
    DateTime? RejectedAtUtc,
    DateTime? PostedAtUtc);
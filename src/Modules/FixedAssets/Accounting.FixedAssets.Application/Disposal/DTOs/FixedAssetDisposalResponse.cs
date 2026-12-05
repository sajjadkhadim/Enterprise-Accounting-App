
using Accounting.FixedAssets.Domain.Disposal.Enums;

namespace Accounting.FixedAssets.Application.Disposal.DTOs;

public sealed record FixedAssetDisposalResponse(
    Guid Id,
    Guid FixedAssetId,
    AssetDisposalMethod DisposalMethod,
    DateOnly DisposalDate,
    decimal OriginalCost,
    decimal AccumulatedDepreciation,
    decimal AccumulatedImpairment,
    decimal RevaluationAdjustment,
    decimal NetBookValue,
    decimal DisposalProceeds,
    decimal GainOrLoss,
    string CurrencyCode,
    string? Description,
    Guid? JournalEntryId,
    DateTime CreatedAtUtc,
    DateTime? PostedAtUtc);


using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record ReverseFixedAssetDepreciationResponse(
    Guid DepreciationId,
    Guid FixedAssetId,
    Guid OriginalJournalEntryId,
    Guid ReversalJournalEntryId,
    decimal ReversedDepreciationAmount,
    decimal RemainingAccumulatedDepreciation,
    decimal NetBookValue,
    DepreciationEntryStatus Status,
    DateTime ReversedAtUtc);

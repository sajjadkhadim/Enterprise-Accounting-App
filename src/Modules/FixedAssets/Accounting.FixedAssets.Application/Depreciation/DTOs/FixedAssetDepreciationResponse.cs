using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record FixedAssetDepreciationResponse(
    Guid Id,
    Guid FixedAssetId,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal DepreciationAmount,
    decimal AccumulatedDepreciationBefore,
    decimal AccumulatedDepreciationAfter,
    Guid? JournalEntryId,
    DepreciationEntryStatus Status,
    DateTime CreatedAtUtc,
    DateTime? PostedAtUtc,
    DateTime? ReversedAtUtc);
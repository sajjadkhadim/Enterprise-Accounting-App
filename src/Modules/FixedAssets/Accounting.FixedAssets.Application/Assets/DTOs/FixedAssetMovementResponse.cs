
namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record FixedAssetMovementResponse(
    Guid Id,
    DateOnly EffectiveDate,
    DateTime RecordedAtUtc,
    string MovementType,
    Guid CategoryId,
    Guid AssetAccountId,
    Guid AccumulatedDepreciationAccountId,
    Guid? JournalEntryId,
    string CurrencyCode,
    decimal PreviousAcquisitionCost,
    decimal AcquisitionCost,
    decimal PreviousAccumulatedDepreciation,
    decimal AccumulatedDepreciation,
    decimal PreviousAccumulatedImpairment,
    decimal AccumulatedImpairment,
    decimal PreviousRevaluationAdjustment,
    decimal RevaluationAdjustment,
    decimal PreviousNetBookValue,
    decimal NetBookValue);

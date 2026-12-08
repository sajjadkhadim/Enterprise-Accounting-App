
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record FixedAssetResponse(
    Guid Id,
    Guid CategoryId,
    string AssetCode,
    string Name,
    string? Description,
    string? SerialNumber,
    AssetAcquisitionType AcquisitionType,
    DateOnly AcquisitionDate,
    DateOnly CapitalizationDate,
    decimal AcquisitionCost,
    decimal ResidualValue,
    decimal AccumulatedDepreciation,
    decimal NetBookValue,
    string CurrencyCode,
    DepreciationMethod DepreciationMethod,
    DepreciationFrequency DepreciationFrequency,
    int UsefulLifeMonths,
    decimal? EstimatedTotalUnits,
    string? ProductionUnitOfMeasure,
    FixedAssetStatus Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    Guid? AcquisitionJournalEntryId = null,
    decimal AccumulatedImpairment = 0,
    decimal RevaluationAdjustment = 0,
    decimal RevaluationSurplusBalance = 0,
    decimal DepreciableAmount = 0);

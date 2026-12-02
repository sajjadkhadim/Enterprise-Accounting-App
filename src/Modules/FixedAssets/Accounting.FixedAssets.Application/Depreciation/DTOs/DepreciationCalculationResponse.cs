
namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record DepreciationCalculationResponse(
    Guid FixedAssetId,
    string AssetCode,
    string AssetName,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal AcquisitionCost,
    decimal ResidualValue,
    decimal DepreciableAmount,
    decimal AccumulatedDepreciationBefore,
    decimal DepreciationAmount,
    decimal AccumulatedDepreciationAfter,
    decimal NetBookValueAfter,
    int UsefulLifeMonths,
    string DepreciationMethod,
    string DepreciationFrequency,
    string CurrencyCode,
    decimal? EstimatedTotalUnits,
    decimal? UnitsProduced,
    string? ProductionUnitOfMeasure);

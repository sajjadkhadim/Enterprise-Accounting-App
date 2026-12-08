
namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record FixedAssetDepreciationForecastResponse(
    Guid FixedAssetId,
    string AssetCode,
    string AssetName,
    string CurrencyCode,
    string DepreciationMethod,
    string DepreciationFrequency,
    DateOnly ForecastStartDate,
    DateOnly ForecastEndDate,
    decimal OpeningNetBookValue,
    decimal TotalForecastDepreciation,
    decimal ClosingNetBookValue,
    IReadOnlyList<FixedAssetDepreciationForecastPeriodResponse> Periods);

public sealed record FixedAssetDepreciationForecastPeriodResponse(
    int PeriodNumber,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal OpeningNetBookValue,
    decimal PlannedUnits,
    decimal DepreciationExpense,
    decimal AccumulatedDepreciation,
    decimal ClosingNetBookValue);

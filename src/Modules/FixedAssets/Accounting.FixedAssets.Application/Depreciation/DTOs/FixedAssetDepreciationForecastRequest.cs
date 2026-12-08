
namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record FixedAssetDepreciationForecastRequest(
    DateOnly ForecastStartDate,
    int NumberOfPeriods,
    IReadOnlyDictionary<DateOnly, decimal>? PlannedUnitsByPeriod = null);

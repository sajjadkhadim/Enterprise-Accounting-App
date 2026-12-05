
namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record FixedAssetDepreciationForecastPeriodSummaryResponse(
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal TotalForecastDepreciation,
    int AssetCount,
    string CurrencyCode);

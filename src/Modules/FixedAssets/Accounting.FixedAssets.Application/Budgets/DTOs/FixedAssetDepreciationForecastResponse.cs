
namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record FixedAssetDepreciationForecastResponse(
    DateOnly StartDate,
    DateOnly EndDate,
    string CurrencyCode,
    decimal TotalForecastDepreciation,
    IReadOnlyList<FixedAssetDepreciationForecastLineResponse> Lines,
    IReadOnlyList<FixedAssetDepreciationForecastPeriodSummaryResponse> PeriodSummaries);

public sealed record FixedAssetDepreciationForecastLineResponse(
    Guid FixedAssetId,
    string AssetCode,
    string AssetName,
    Guid CategoryId,
    string CategoryName,
    string DepreciationMethod,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal OpeningNetBookValue,
    decimal ForecastDepreciation,
    decimal ClosingNetBookValue,
    string CurrencyCode);

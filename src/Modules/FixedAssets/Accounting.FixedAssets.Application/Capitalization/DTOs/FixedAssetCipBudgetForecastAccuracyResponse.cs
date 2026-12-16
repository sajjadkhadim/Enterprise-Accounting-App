
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetForecastAccuracyResponse(
    Guid CipProjectId,
    string ProjectCode,
    string ProjectName,
    string CurrencyCode,
    int TotalForecastSnapshots,
    decimal AverageAbsoluteVariance,
    decimal AverageAccuracyPercentage,
    decimal LatestForecastedCost,
    decimal LatestActualCost,
    decimal LatestVariance,
    decimal LatestVariancePercentage,
    DateTime GeneratedAtUtc);

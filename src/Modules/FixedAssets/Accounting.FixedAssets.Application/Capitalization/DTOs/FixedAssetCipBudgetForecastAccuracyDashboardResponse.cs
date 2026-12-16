
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetForecastAccuracyDashboardResponse(
    int TotalCompletedProjects,
    int ProjectsWithForecastHistory,
    int OverForecastProjects,
    int UnderForecastProjects,
    decimal AverageForecastAccuracyPercentage,
    decimal AverageAbsoluteVariance,
    decimal TotalLatestForecastedCost,
    decimal TotalActualCost,
    decimal TotalLatestVariance,
    string CurrencyCode,
    DateTime GeneratedAtUtc,
    IReadOnlyList<FixedAssetCipBudgetForecastAccuracyResponse> ProjectAccuracies);

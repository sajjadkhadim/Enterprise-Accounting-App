
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetForecastTrendResponse(
    Guid CipProjectId,
    string ProjectCode,
    string ProjectName,
    string CurrencyCode,
    int TotalSnapshots,
    DateTime FirstForecastedAtUtc,
    DateTime LatestForecastedAtUtc,
    decimal FirstForecastedTotalCost,
    decimal LatestForecastedTotalCost,
    decimal FirstActualCostAtForecast,
    decimal LatestActualCostAtForecast,
    decimal ForecastCostChange,
    decimal ForecastCostChangePercentage,
    decimal ActualCostChange,
    decimal ActualCostChangePercentage,
    decimal LatestForecastedBudgetVariance,
    decimal LatestForecastedBudgetUtilizationPercentage,
    string TrendDirection,
    DateTime GeneratedAtUtc,
    IReadOnlyList<FixedAssetCipBudgetForecastTrendPoint> TrendPoints);

public sealed record FixedAssetCipBudgetForecastTrendPoint(
    DateTime ForecastedAtUtc,
    decimal ActualCostAtForecast,
    decimal ForecastedTotalCost,
    decimal ApprovedBudget,
    decimal ForecastedBudgetVariance,
    decimal ForecastedBudgetUtilizationPercentage);

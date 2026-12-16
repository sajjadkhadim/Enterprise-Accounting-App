namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetForecastDashboardResponse(
    int TotalProjects,
    int ForecastedOverBudgetProjects,
    decimal TotalApprovedBudget,
    decimal TotalAccumulatedCost,
    decimal TotalForecastedCost,
    decimal TotalForecastedVariance,
    decimal AverageForecastedUtilizationPercentage,
    string CurrencyCode,
    DateTime GeneratedAtUtc,
    IReadOnlyList<FixedAssetCipBudgetForecastResponse> ProjectForecasts);
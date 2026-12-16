namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetForecastResponse(
    Guid CipProjectId,
    string ProjectCode,
    string ProjectName,
    string CurrencyCode,
    decimal ApprovedBudget,
    decimal TotalAccumulatedCost,
    decimal AverageDailyCost,
    int RemainingDays,
    decimal ForecastedTotalCost,
    decimal ForecastedBudgetVariance,
    decimal ForecastedBudgetUtilizationPercentage,
    bool IsForecastOverBudget,
    DateTime GeneratedAtUtc);
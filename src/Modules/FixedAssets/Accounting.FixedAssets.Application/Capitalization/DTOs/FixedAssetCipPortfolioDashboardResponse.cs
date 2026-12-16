namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipPortfolioDashboardResponse(
    int TotalProjects,
    int ActiveProjects,
    int CompletedProjects,
    int CapitalizedProjects,
    int CancelledProjects,
    int OverBudgetProjects,
    decimal TotalApprovedBudget,
    decimal TotalAccumulatedCost,
    decimal TotalBudgetVariance,
    decimal AverageBudgetUtilizationPercentage,
    decimal TotalCapitalizedValue,
    string CurrencyCode,
    DateTime GeneratedAtUtc);
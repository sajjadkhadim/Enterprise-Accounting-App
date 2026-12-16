namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetDashboardResponse(
    int TotalProjects,
    int ProjectsWithApprovedBudget,
    int OverBudgetProjects,
    decimal TotalApprovedBudget,
    decimal TotalAccumulatedCost,
    decimal TotalRemainingBudget,
    decimal OverallBudgetUtilizationPercentage,
    string CurrencyCode,
    DateTime GeneratedAtUtc,
    IReadOnlyList<FixedAssetCipProjectBudgetResponse> ProjectBudgets);
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetForecastRiskDashboardResponse(
    int TotalProjectsAssessed,
    int HighRiskProjects,
    int MediumRiskProjects,
    int LowRiskProjects,
    int UnknownRiskProjects,
    int OverdueProjects,
    int ForecastOverBudgetProjects,
    decimal TotalApprovedBudget,
    decimal TotalForecastedCost,
    string CurrencyCode,
    DateTime GeneratedAtUtc,
    IReadOnlyList<FixedAssetCipBudgetForecastRiskResponse> ProjectRisks);
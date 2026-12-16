
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetForecastRiskResponse(
    Guid CipProjectId,
    string ProjectCode,
    string ProjectName,
    string CurrencyCode,
    string OverallRiskLevel,
    string BudgetRiskLevel,
    string ScheduleRiskLevel,
    decimal ApprovedBudget,
    decimal TotalAccumulatedCost,
    decimal BudgetUtilizationPercentage,
    decimal? ForecastedTotalCost,
    decimal? ForecastedBudgetVariance,
    DateTime? ExpectedCompletionDateUtc,
    int? DaysUntilExpectedCompletion,
    bool IsOverdue,
    IReadOnlyList<string> RiskFactors,
    IReadOnlyList<string> RecommendedActions,
    DateTime AssessedAtUtc);

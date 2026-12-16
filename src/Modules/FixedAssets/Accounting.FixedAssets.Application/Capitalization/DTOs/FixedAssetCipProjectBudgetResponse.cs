namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipProjectBudgetResponse(
    Guid ProjectId,
    string ProjectCode,
    string ProjectName,
    decimal ApprovedBudget,
    decimal TotalAccumulatedCost,
    decimal BudgetVariance,
    decimal BudgetUtilizationPercentage,
    string CurrencyCode,
    Guid? BudgetApprovedByUserId,
    DateTime? BudgetApprovedAtUtc,
    bool IsOverBudget);
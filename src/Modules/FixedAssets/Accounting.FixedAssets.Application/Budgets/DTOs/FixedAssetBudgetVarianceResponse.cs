namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record FixedAssetBudgetVarianceResponse(
    int FiscalYear,
    string CurrencyCode,
    decimal TotalBudgetAmount,
    decimal TotalActualAmount,
    decimal RemainingBudget,
    decimal UtilizationPercentage,
    IReadOnlyList<FixedAssetBudgetVarianceLineResponse> Lines);

public sealed record FixedAssetBudgetVarianceLineResponse(
    Guid CategoryId,
    string CategoryCode,
    string CategoryName,
    decimal BudgetAmount,
    decimal ActualAmount,
    decimal RemainingBudget,
    decimal UtilizationPercentage,
    int PlannedQuantity,
    int ActualQuantity,
    int QuantityVariance);
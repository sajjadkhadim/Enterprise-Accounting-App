namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record FixedAssetBudgetVarianceQuery(
    int FiscalYear,
    Guid? CategoryId = null);
namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record CreateFixedAssetBudgetRequest(
    string BudgetCode,
    string Name,
    string? Description,
    int FiscalYear,
    DateOnly StartDate,
    DateOnly EndDate,
    string CurrencyCode,
    IReadOnlyList<FixedAssetBudgetLineRequest> Lines);
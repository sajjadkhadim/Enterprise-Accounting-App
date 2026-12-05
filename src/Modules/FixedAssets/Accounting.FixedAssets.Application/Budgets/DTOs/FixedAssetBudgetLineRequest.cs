namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record FixedAssetBudgetLineRequest(
    Guid CategoryId,
    string Description,
    DateOnly ExpectedAcquisitionDate,
    int PlannedQuantity,
    decimal UnitBudgetAmount);
namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record UpdateFixedAssetBudgetLineRequest(
    Guid CategoryId,
    string Description,
    DateOnly ExpectedAcquisitionDate,
    int PlannedQuantity,
    decimal UnitBudgetAmount);
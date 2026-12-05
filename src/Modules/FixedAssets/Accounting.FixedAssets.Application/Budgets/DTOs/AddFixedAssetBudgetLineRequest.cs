namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record AddFixedAssetBudgetLineRequest(
    Guid CategoryId,
    string Description,
    DateOnly ExpectedAcquisitionDate,
    int PlannedQuantity,
    decimal UnitBudgetAmount);
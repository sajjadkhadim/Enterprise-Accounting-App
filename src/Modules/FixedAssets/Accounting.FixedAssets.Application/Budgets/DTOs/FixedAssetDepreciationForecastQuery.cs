namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record FixedAssetDepreciationForecastQuery(
    DateOnly StartDate,
    DateOnly EndDate,
    Guid? CategoryId = null,
    Guid? FixedAssetId = null);
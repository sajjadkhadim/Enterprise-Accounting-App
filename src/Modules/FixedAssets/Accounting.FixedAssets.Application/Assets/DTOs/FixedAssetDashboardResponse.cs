namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record FixedAssetDashboardResponse(
    int TotalAssets,
    int ActiveAssets,
    int FullyDepreciatedAssets,
    int DisposedAssets,
    int WrittenOffAssets,
    IReadOnlyList<FixedAssetDashboardCurrencySummary> CurrencySummaries,
    IReadOnlyList<FixedAssetDashboardCategorySummary> CategorySummaries);

public sealed record FixedAssetDashboardCurrencySummary(
    string CurrencyCode,
    int AssetCount,
    decimal AcquisitionCost,
    decimal AccumulatedDepreciation,
    decimal AccumulatedImpairment,
    decimal RevaluationAdjustment,
    decimal NetBookValue);

public sealed record FixedAssetDashboardCategorySummary(
    Guid CategoryId,
    string CategoryName,
    int AssetCount,
    decimal NetBookValue);
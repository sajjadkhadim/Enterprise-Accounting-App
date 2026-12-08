
namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record FixedAssetDepreciationVarianceReportResponse(
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    int TotalAssets,
    decimal TotalForecastDepreciation,
    decimal TotalActualDepreciation,
    decimal TotalVariance,
    int FullyPostedAssets,
    int PartiallyPostedAssets,
    int NotPostedAssets,
    IReadOnlyList<FixedAssetDepreciationVarianceResponse> Items);


namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record FixedAssetDepreciationVarianceResponse(
    Guid FixedAssetId,
    string AssetCode,
    string AssetName,
    string CurrencyCode,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal ForecastDepreciation,
    decimal ActualDepreciation,
    decimal Variance,
    decimal VariancePercentage,
    bool IsFullyPosted);

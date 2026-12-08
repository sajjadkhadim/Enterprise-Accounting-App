
namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record FixedAssetDepreciationVarianceQuery(
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    Guid? CategoryId = null,
    Guid? FixedAssetId = null);

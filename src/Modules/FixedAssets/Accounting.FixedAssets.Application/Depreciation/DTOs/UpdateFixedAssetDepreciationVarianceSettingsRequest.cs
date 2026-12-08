namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record UpdateFixedAssetDepreciationVarianceSettingsRequest(
    decimal WarningThresholdPercentage,
    decimal CriticalThresholdPercentage,
    decimal WarningThresholdAmount,
    decimal CriticalThresholdAmount);
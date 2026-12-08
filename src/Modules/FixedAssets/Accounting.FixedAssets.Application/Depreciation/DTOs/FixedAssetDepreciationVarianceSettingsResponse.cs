namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record FixedAssetDepreciationVarianceSettingsResponse(
    Guid CompanyId,
    Guid AccountingBookId,
    decimal WarningThresholdPercentage,
    decimal CriticalThresholdPercentage,
    decimal WarningThresholdAmount,
    decimal CriticalThresholdAmount,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
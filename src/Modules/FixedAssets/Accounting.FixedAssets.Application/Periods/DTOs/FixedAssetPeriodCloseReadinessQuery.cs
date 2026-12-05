namespace Accounting.FixedAssets.Application.Periods.DTOs;

public sealed record FixedAssetPeriodCloseReadinessQuery(
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate);

namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record CreateFixedAssetDepreciationRequest(
    Guid FixedAssetId,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal DepreciationAmount,
    decimal? UnitsProduced = null);

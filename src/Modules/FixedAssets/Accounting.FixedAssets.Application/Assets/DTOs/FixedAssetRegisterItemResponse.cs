
namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record FixedAssetRegisterItemResponse(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    string AssetCode,
    string Name,
    string? SerialNumber,
    DateOnly AcquisitionDate,
    decimal AcquisitionCost,
    decimal ResidualValue,
    decimal AccumulatedDepreciation,
    decimal AccumulatedImpairment,
    decimal RevaluationAdjustment,
    decimal NetBookValue,
    string CurrencyCode,
    int DepreciationMethod,
    int Status);

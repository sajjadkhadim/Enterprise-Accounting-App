
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record CreateFixedAssetRequest(
    Guid CategoryId,
    string AssetCode,
    string Name,
    string? Description,
    string? SerialNumber,
    AssetAcquisitionType AcquisitionType,
    DateOnly AcquisitionDate,
    DateOnly CapitalizationDate,
    decimal AcquisitionCost,
    decimal ResidualValue,
    string CurrencyCode,
    DepreciationMethod DepreciationMethod,
    DepreciationFrequency DepreciationFrequency,
    int UsefulLifeMonths,
    decimal? EstimatedTotalUnits = null,
    string? ProductionUnitOfMeasure = null);

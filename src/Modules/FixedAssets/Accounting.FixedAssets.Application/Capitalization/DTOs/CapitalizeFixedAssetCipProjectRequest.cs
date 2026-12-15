
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record CapitalizeFixedAssetCipProjectRequest(
    Guid ProjectId,
    Guid AccountingBookId,
    Guid CategoryId,
    string AssetCode,
    string? AssetName,
    DateOnly AcquisitionDate,
    DateOnly CapitalizationDate,
    decimal ResidualValue,
    DepreciationMethod DepreciationMethod,
    DepreciationFrequency DepreciationFrequency,
    int UsefulLifeMonths,
    decimal? EstimatedTotalUnits = null,
    string? ProductionUnitOfMeasure = null);

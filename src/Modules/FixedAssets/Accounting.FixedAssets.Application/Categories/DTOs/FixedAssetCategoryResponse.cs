using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Application.Categories.DTOs;

public sealed record FixedAssetCategoryResponse(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    Guid AssetAccountId,
    Guid ConstructionInProgressAccountId,
    Guid AccumulatedDepreciationAccountId,
    Guid DepreciationExpenseAccountId,
    DepreciationMethod DefaultDepreciationMethod,
    int DefaultUsefulLifeMonths,
    decimal DefaultResidualValuePercentage,
    FixedAssetMeasurementModel MeasurementModel,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
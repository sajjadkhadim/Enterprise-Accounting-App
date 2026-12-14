
using Accounting.FixedAssets.Domain.Assets.Enums;

namespace Accounting.FixedAssets.Application.Categories.DTOs;

public sealed record ChangeFixedAssetCategoryMeasurementModelRequest(
    FixedAssetMeasurementModel MeasurementModel,
    DateOnly EffectiveFromDate);

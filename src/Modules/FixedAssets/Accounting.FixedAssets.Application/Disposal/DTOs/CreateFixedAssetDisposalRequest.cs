using Accounting.FixedAssets.Domain.Disposal.Enums;

namespace Accounting.FixedAssets.Application.Disposal.DTOs;

public sealed record CreateFixedAssetDisposalRequest(
    Guid FixedAssetId,
    AssetDisposalMethod DisposalMethod,
    AssetDisposalScope DisposalScope,
    decimal DisposalPercentage,
    DateOnly DisposalDate,
    decimal DisposalProceeds,
    decimal DisposalCosts,
    string? Description);
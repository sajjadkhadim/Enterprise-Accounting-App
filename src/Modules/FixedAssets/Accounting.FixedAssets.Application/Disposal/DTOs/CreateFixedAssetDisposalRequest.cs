using Accounting.FixedAssets.Domain.Disposal.Enums;

namespace Accounting.FixedAssets.Application.Disposal.DTOs;

public sealed record CreateFixedAssetDisposalRequest(
    Guid FixedAssetId,
    AssetDisposalMethod DisposalMethod,
    DateOnly DisposalDate,
    decimal DisposalProceeds,
    string? Description);
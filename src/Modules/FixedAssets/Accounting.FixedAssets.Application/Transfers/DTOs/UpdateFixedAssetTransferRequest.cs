namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record UpdateFixedAssetTransferRequest(
    Guid ToCategoryId);
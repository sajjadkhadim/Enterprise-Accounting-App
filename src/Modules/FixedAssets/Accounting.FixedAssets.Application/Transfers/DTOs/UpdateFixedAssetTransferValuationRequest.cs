using Accounting.FixedAssets.Domain.Transfers.Enums;

namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record UpdateFixedAssetTransferValuationRequest(
    FixedAssetTransferValuationMethod ValuationMethod,
    decimal? TransferValue);
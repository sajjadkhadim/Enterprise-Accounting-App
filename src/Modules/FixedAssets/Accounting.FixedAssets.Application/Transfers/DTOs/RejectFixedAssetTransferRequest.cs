namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record RejectFixedAssetTransferRequest(
    string RejectionReason);
namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record ReverseFixedAssetTransferRequest(
    DateOnly ReversalDate,
    string Reason);
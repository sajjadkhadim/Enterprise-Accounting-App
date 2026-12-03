namespace Accounting.FixedAssets.Domain.Transfers.Enums;

public enum FixedAssetTransferStatus
{
    Draft = 1,
    Posted = 2,
    Reversed = 3,
    Cancelled = 4,
    PendingApproval = 5,
    Approved = 6,
    Rejected = 7
}
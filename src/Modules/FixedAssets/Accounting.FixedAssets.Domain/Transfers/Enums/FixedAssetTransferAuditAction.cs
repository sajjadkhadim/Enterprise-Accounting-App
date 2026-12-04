namespace Accounting.FixedAssets.Domain.Transfers.Enums;

public enum FixedAssetTransferAuditAction
{
    Created = 1,
    DestinationCategoryUpdated = 2,
    Cancelled = 3,
    Posted = 4,
    Reversed = 5,
    SubmittedForApproval = 6,
    Approved = 7,
    Rejected = 8,
    ValuationUpdated = 9
}
namespace Accounting.FixedAssets.Domain.Revaluations.Enums;

public enum AssetRevaluationStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Posted = 4,
    Reversed = 5,
    Rejected = 6,
    Cancelled = 7
}
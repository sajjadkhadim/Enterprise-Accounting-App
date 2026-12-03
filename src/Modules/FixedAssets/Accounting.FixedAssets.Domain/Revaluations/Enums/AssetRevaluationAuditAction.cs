namespace Accounting.FixedAssets.Domain.Revaluations.Enums;

public enum AssetRevaluationAuditAction
{
    Created = 1,
    Updated = 2,
    SubmittedForApproval = 3,
    Approved = 4,
    Rejected = 5,
    Posted = 6,
    Reversed = 7,
    Cancelled = 8
}
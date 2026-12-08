namespace Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

public enum PhysicalVerificationAuditAction
{
    Created = 1,
    Started = 2,
    ItemInspected = 3,
    SubmittedForReview = 4,
    Completed = 5,
    Cancelled = 6,
    ItemUpdated = 7
}
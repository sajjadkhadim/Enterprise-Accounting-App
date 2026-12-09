
namespace Accounting.FixedAssets.Domain.Insurance.Enums;

public enum InsuranceAuditAction
{
    PolicyCreated = 1,
    PolicyUpdated = 2,
    PolicyActivated = 3,
    PolicyCancelled = 4,
    PolicyExpired = 5,
    AssetCoverageAdded = 6,
    AssetCoverageUpdated = 7,
    AssetCoverageRemoved = 8,
    ClaimCreated = 9,
    ClaimSubmitted = 10,
    ClaimReviewStarted = 11,
    ClaimApproved = 12,
    ClaimPartiallyApproved = 13,
    ClaimRejected = 14,
    ClaimSettled = 15,
    ClaimWithdrawn = 16,
    PremiumPaymentRecorded = 17,
    PolicyRenewed = 18
}

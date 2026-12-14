namespace Accounting.FixedAssets.Domain.Leases.Enums;

public enum LeasePaymentTransactionStatus
{
    PendingApproval = 1,
    Approved = 2,
    Posted = 3,
    Rejected = 4,
    Cancelled = 5
}
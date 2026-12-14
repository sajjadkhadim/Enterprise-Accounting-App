namespace Accounting.FixedAssets.Domain.Leases.Enums;

public enum LeasePaymentStatus
{
    Scheduled = 1,
    Due = 2,
    Paid = 3,
    PartiallyPaid = 4,
    Overdue = 5,
    Cancelled = 6
}
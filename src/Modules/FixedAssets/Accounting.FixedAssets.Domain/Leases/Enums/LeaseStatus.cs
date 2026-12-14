namespace Accounting.FixedAssets.Domain.Leases.Enums;

public enum LeaseStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Active = 4,
    Modified = 5,
    Terminated = 6,
    Completed = 7,
    Cancelled = 8
}
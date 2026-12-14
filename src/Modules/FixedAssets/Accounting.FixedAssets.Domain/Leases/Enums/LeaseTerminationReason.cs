namespace Accounting.FixedAssets.Domain.Leases.Enums;

public enum LeaseTerminationReason
{
    ContractExpired = 1,
    EarlyTermination = 2,
    PurchaseOfUnderlyingAsset = 3,
    ContractCancelled = 4,
    Other = 5
}
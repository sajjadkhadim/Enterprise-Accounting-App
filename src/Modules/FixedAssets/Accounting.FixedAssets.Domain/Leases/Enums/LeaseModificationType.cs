namespace Accounting.FixedAssets.Domain.Leases.Enums;

public enum LeaseModificationType
{
    IncreaseInScope = 1,
    DecreaseInScope = 2,
    ChangeInConsideration = 3,
    ChangeInLeaseTerm = 4,
    ChangeInDiscountRate = 5,
    Other = 6
}
namespace Accounting.FixedAssets.Domain.Leases.Enums;

public enum LeaseLiabilityTransactionType
{
    InitialRecognition = 1,
    InterestAccrual = 2,
    Payment = 3,
    RemeasurementIncrease = 4,
    RemeasurementDecrease = 5,
    ModificationIncrease = 6,
    ModificationDecrease = 7,
    Termination = 8,
    Reversal = 9
}
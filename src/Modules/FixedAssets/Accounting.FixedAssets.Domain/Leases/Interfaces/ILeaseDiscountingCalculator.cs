namespace Accounting.FixedAssets.Domain.Leases.Interfaces;

public interface ILeaseDiscountingCalculator
{
    decimal CalculatePresentValue(
        decimal periodicPayment,
        decimal periodicDiscountRate,
        int paymentCount,
        bool paymentsInAdvance);

    decimal CalculatePresentValueOfSinglePayment(
        decimal futurePayment,
        decimal periodicDiscountRate,
        int periodNumber);
}
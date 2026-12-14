using Accounting.FixedAssets.Domain.Leases.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class LeaseDiscountingCalculator : ILeaseDiscountingCalculator
{
    public decimal CalculatePresentValue(
        decimal periodicPayment,
        decimal periodicDiscountRate,
        int paymentCount,
        bool paymentsInAdvance)
    {
        if (periodicPayment < 0)
            throw new ArgumentOutOfRangeException(nameof(periodicPayment));

        if (periodicDiscountRate < 0 || periodicDiscountRate >= 1)
            throw new ArgumentOutOfRangeException(nameof(periodicDiscountRate));

        if (paymentCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(paymentCount));

        decimal presentValue = 0m;

        for (var period = 0; period < paymentCount; period++)
        {
            var exponent = paymentsInAdvance ? period : period + 1;

            var discountFactor = periodicDiscountRate == 0
                ? 1m
                : 1m / (decimal)Math.Pow(
                    (double)(1m + periodicDiscountRate), exponent);

            presentValue += periodicPayment * discountFactor;
        }

        return decimal.Round(
            presentValue, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculatePresentValueOfSinglePayment(
        decimal futurePayment,
        decimal periodicDiscountRate,
        int periodNumber)
    {
        if (futurePayment < 0)
            throw new ArgumentOutOfRangeException(nameof(futurePayment));

        if (periodicDiscountRate < 0 || periodicDiscountRate >= 1)
            throw new ArgumentOutOfRangeException(nameof(periodicDiscountRate));

        if (periodNumber < 0)
            throw new ArgumentOutOfRangeException(nameof(periodNumber));

        if (periodicDiscountRate == 0)
            return decimal.Round(
                futurePayment, 2, MidpointRounding.AwayFromZero);

        var discountFactor = 1m / (decimal)Math.Pow(
            (double)(1m + periodicDiscountRate), periodNumber);

        return decimal.Round(
            futurePayment * discountFactor,
            2,
            MidpointRounding.AwayFromZero);
    }
}
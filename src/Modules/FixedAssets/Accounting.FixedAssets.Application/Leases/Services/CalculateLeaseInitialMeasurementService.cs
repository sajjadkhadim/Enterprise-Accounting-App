
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.FixedAssets.Domain.Leases.ValueObjects;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class CalculateLeaseInitialMeasurementService
{
    private readonly ILeaseDiscountingCalculator _discountingCalculator;

    public CalculateLeaseInitialMeasurementService(
        ILeaseDiscountingCalculator discountingCalculator)
    {
        _discountingCalculator = discountingCalculator;
    }

    public LeaseInitialMeasurement Calculate(FixedAssetLease lease)
    {
        ArgumentNullException.ThrowIfNull(lease);

        var periodsPerYear = lease.PaymentFrequency switch
        {
            Domain.Leases.Enums.LeasePaymentFrequency.Weekly => 52,
            Domain.Leases.Enums.LeasePaymentFrequency.Monthly => 12,
            Domain.Leases.Enums.LeasePaymentFrequency.Quarterly => 4,
            Domain.Leases.Enums.LeasePaymentFrequency.SemiAnnually => 2,
            Domain.Leases.Enums.LeasePaymentFrequency.Annually => 1,
            Domain.Leases.Enums.LeasePaymentFrequency.Daily => 365,
            _ => throw new ArgumentOutOfRangeException(
                nameof(lease.PaymentFrequency))
        };

        var periodicRate = (decimal)(
            Math.Pow(
                (double)(1m + lease.DiscountRate),
                1d / periodsPerYear) - 1d);

        var presentValue = _discountingCalculator.CalculatePresentValue(
            lease.PeriodicPayment,
            periodicRate,
            lease.PaymentCount,
            lease.PaymentTiming == Domain.Leases.Enums.LeasePaymentTiming.InAdvance);

        if (lease.PurchaseOptionAmount > 0)
        {
            presentValue += _discountingCalculator.CalculatePresentValueOfSinglePayment(
                lease.PurchaseOptionAmount,
                periodicRate,
                lease.PaymentCount);
        }

        return LeaseInitialMeasurement.Create(
            Math.Round(presentValue, 2, MidpointRounding.AwayFromZero),
            lease.InitialDirectCosts,
            lease.LeaseIncentives,
            lease.InitialRestorationCost);
    }
}

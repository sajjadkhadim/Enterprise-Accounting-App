using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;
using Accounting.FixedAssets.Domain.Leases.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class LeasePaymentScheduleGenerator
    : ILeasePaymentScheduleGenerator
{
    public IReadOnlyList<LeasePaymentSchedule> Generate(
        FixedAssetLease lease)
    {
        ArgumentNullException.ThrowIfNull(lease);

        var schedules = new List<LeasePaymentSchedule>();

        var periodicRate = CalculatePeriodicRate(
            lease.DiscountRate,
            lease.PaymentFrequency);

        var liability = CalculateInitialLiability(
            lease,
            periodicRate);

        for (var period = 1; period <= lease.PaymentCount; period++)
        {
            var dueDate = CalculatePaymentDate(lease, period);

            var interest = lease.PaymentTiming == LeasePaymentTiming.InAdvance
                ? 0m
                : Round(liability * periodicRate);

            var payment = lease.PeriodicPayment;
            var principal = Round(payment - interest);

            if (period == lease.PaymentCount)
            {
                principal = liability;
                payment = Round(principal + interest);
            }

            if (principal < 0 || principal > liability)
                throw new InvalidOperationException(
                    "Invalid lease payment schedule calculation.");

            var closingLiability = Round(liability - principal);

            schedules.Add(new LeasePaymentSchedule(
                lease.TenantId,
                lease.CompanyId,
                lease.AccountingBookId,
                lease.Id,
                period,
                dueDate,
                liability,
                payment,
                interest,
                principal,
                closingLiability,
                lease.CurrencyCode));

            liability = closingLiability;

            if (lease.PaymentTiming == LeasePaymentTiming.InAdvance &&
                period < lease.PaymentCount)
            {
                var nextInterest = Round(liability * periodicRate);
                liability = Round(liability + nextInterest);
            }
        }

        return schedules;
    }

    private static decimal CalculateInitialLiability(
        FixedAssetLease lease,
        decimal periodicRate)
    {
        decimal presentValue = 0m;

        for (var period = 0; period < lease.PaymentCount; period++)
        {
            var exponent = lease.PaymentTiming == LeasePaymentTiming.InAdvance
                ? period
                : period + 1;

            var discountFactor = periodicRate == 0m
                ? 1m
                : 1m / (decimal)Math.Pow(
                    (double)(1m + periodicRate), exponent);

            presentValue += lease.PeriodicPayment * discountFactor;
        }

        if (lease.HasPurchaseOption &&
            lease.ReasonablyCertainToExercisePurchaseOption)
        {
            presentValue += lease.PurchaseOptionAmount /
                (decimal)Math.Pow(
                    (double)(1m + periodicRate), lease.PaymentCount);
        }

        return Round(presentValue);
    }

    private static decimal CalculatePeriodicRate(
        decimal annualRate,
        LeasePaymentFrequency frequency)
    {
        var periodsPerYear = frequency switch
        {
            LeasePaymentFrequency.Weekly => 52,
            LeasePaymentFrequency.Daily => 365,
            LeasePaymentFrequency.Monthly => 12,
            LeasePaymentFrequency.Quarterly => 4,
            LeasePaymentFrequency.SemiAnnually => 2,
            LeasePaymentFrequency.Annually => 1,
            _ => throw new InvalidOperationException(
                "Unsupported lease payment frequency.")
        };

        return (decimal)Math.Pow(
            (double)(1m + annualRate),
            1d / periodsPerYear) - 1m;
    }

    private static DateOnly CalculatePaymentDate(
        FixedAssetLease lease,
        int period)
    {
        var interval = lease.PaymentFrequency switch
        {
            LeasePaymentFrequency.Weekly => period * 7,
            LeasePaymentFrequency.Daily => period,
            LeasePaymentFrequency.Monthly => period,
            LeasePaymentFrequency.Quarterly => period * 3,
            LeasePaymentFrequency.SemiAnnually => period * 6,
            LeasePaymentFrequency.Annually => period * 12,
            _ => throw new InvalidOperationException(
                "Unsupported lease payment frequency.")
        };

        if (lease.PaymentTiming == LeasePaymentTiming.InAdvance)
            interval = lease.PaymentFrequency switch
            {
                LeasePaymentFrequency.Weekly => (period - 1) * 7,
                LeasePaymentFrequency.Daily => period - 1,
                LeasePaymentFrequency.Monthly => period - 1,
                LeasePaymentFrequency.Quarterly => (period - 1) * 3,
                LeasePaymentFrequency.SemiAnnually => (period - 1) * 6,
                LeasePaymentFrequency.Annually => (period - 1) * 12,
                _ => interval
            };

        return lease.PaymentFrequency switch
        {
            LeasePaymentFrequency.Weekly or LeasePaymentFrequency.Daily =>
                lease.StartDate.AddDays(interval),
            _ => lease.StartDate.AddMonths(interval)
        };
    }

    private static decimal Round(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
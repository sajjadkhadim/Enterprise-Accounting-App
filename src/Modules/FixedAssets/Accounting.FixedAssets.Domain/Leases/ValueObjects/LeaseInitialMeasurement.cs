namespace Accounting.FixedAssets.Domain.Leases.ValueObjects;

public sealed record LeaseInitialMeasurement(
    decimal InitialLeaseLiability,
    decimal InitialRightOfUseAsset,
    decimal PresentValueOfLeasePayments,
    decimal InitialDirectCosts,
    decimal LeaseIncentives,
    decimal InitialRestorationCost)
{
    public static LeaseInitialMeasurement Create(
        decimal presentValueOfLeasePayments,
        decimal initialDirectCosts,
        decimal leaseIncentives,
        decimal initialRestorationCost)
    {
        if (presentValueOfLeasePayments < 0 ||
            initialDirectCosts < 0 ||
            leaseIncentives < 0 ||
            initialRestorationCost < 0)
            throw new ArgumentException("Measurement amounts cannot be negative.");

        var liability = Round(presentValueOfLeasePayments);

        var rightOfUseAsset = Round(
            liability +
            initialDirectCosts -
            leaseIncentives +
            initialRestorationCost);

        if (rightOfUseAsset < 0)
            throw new InvalidOperationException(
                "Initial right-of-use asset cannot be negative.");

        return new LeaseInitialMeasurement(
            liability,
            rightOfUseAsset,
            Round(presentValueOfLeasePayments),
            Round(initialDirectCosts),
            Round(leaseIncentives),
            Round(initialRestorationCost));
    }

    private static decimal Round(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
namespace Accounting.FixedAssets.Domain.Leases.ValueObjects;

public sealed record LeasePaymentCalculation(
    int PeriodNumber,
    DateOnly PaymentDate,
    decimal OpeningLiability,
    decimal PaymentAmount,
    decimal InterestExpense,
    decimal PrincipalPayment,
    decimal ClosingLiability)
{
    public static LeasePaymentCalculation Create(
        int periodNumber,
        DateOnly paymentDate,
        decimal openingLiability,
        decimal paymentAmount,
        decimal interestExpense)
    {
        if (periodNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(periodNumber));

        if (paymentDate == default)
            throw new ArgumentException("Payment date is required.");

        if (openingLiability < 0 || paymentAmount < 0 || interestExpense < 0)
            throw new ArgumentException("Calculation amounts cannot be negative.");

        var principal = Round(paymentAmount - interestExpense);

        if (principal < 0)
            throw new InvalidOperationException(
                "Payment cannot be less than the interest expense.");

        if (principal > Round(openingLiability))
            throw new InvalidOperationException(
                "Principal payment cannot exceed the opening lease liability.");

        var closingLiability = Round(openingLiability - principal);

        return new LeasePaymentCalculation(
            periodNumber,
            paymentDate,
            Round(openingLiability),
            Round(paymentAmount),
            Round(interestExpense),
            principal,
            closingLiability);
    }

    private static decimal Round(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
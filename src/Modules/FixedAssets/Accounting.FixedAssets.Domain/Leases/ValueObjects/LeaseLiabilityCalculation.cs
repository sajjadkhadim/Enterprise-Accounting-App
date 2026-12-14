namespace Accounting.FixedAssets.Domain.Leases.ValueObjects;

public sealed record LeaseLiabilityCalculation(
    decimal OpeningLiability,
    decimal TotalInterestExpense,
    decimal TotalPrincipalPayments,
    decimal ClosingLiability,
    int PaymentCount,
    string CurrencyCode);
namespace Accounting.CashManagement.Domain.Statements.Models;

public sealed record SupplierPaymentMatchData(
    Guid Id,
    decimal Amount,
    string CurrencyCode,
    DateOnly PaymentDate);
namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementExceptionResponse(
    Guid Id,
    Guid BankStatementId,
    int LineNumber,
    DateOnly TransactionDate,
    string Description,
    string? Reference,
    decimal Debit,
    decimal Credit,
    string CurrencyCode,
    string? IgnoreReason,
    Guid? ResolvedByUserId,
    DateTime? ResolvedAtUtc,
    Guid? SupplierPaymentId)
{
    public string ExceptionType =>
        SupplierPaymentId.HasValue
            ? "SupplierPayment"
            : IgnoreReason is not null
                ? "Ignored"
                : "UnmatchedCredit";

    public bool PotentialSupplierPayment { get; init; }
}
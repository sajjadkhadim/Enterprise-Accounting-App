namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record BankAccountReconciliationSummaryResponse(
    Guid BankAccountId,
    string AccountName,
    string CurrencyCode,
    DateOnly? LastReconciledStatementDate,
    int TotalStatementLines,
    int MatchedLines,
    int SupplierPaymentMatchedLines,
    int PotentialSupplierPaymentLines,
    int UnmatchedLines,
    int IgnoredLines,
    decimal ReconciliationPercentage,
    int OutstandingExceptionCount);
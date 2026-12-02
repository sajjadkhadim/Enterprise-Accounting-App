namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record BankAccountMonthlyReconciliationTrendResponse(
    Guid BankAccountId,
    string AccountName,
    string CurrencyCode,
    DateOnly MonthStart,
    DateOnly MonthEnd,
    int TotalStatements,
    int ReconciledStatements,
    int PartiallyReconciledStatements,
    int MatchedLines,
    int UnmatchedLines,
    int IgnoredLines,
    decimal CompletionPercentage,
    int OutstandingExceptionCount);
namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record BankReconciliationMonthlyTrendResponse(
    DateOnly MonthStart,
    DateOnly MonthEnd,
    int TotalStatements,
    int ReconciledStatements,
    int PartiallyReconciledStatements,
    int CancelledStatements,
    int MatchedLines,
    int UnmatchedLines,
    int IgnoredLines,
    decimal CompletionPercentage,
    int OutstandingExceptionCount);
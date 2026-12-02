namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record BankReconciliationPeriodComparisonResponse(
    DateOnly CurrentPeriodStart,
    DateOnly CurrentPeriodEnd,
    DateOnly PreviousPeriodStart,
    DateOnly PreviousPeriodEnd,
    int CurrentTotalStatements,
    int PreviousTotalStatements,
    int CurrentReconciledStatements,
    int PreviousReconciledStatements,
    int CurrentMatchedLines,
    int PreviousMatchedLines,
    int CurrentUnmatchedLines,
    int PreviousUnmatchedLines,
    decimal CurrentCompletionPercentage,
    decimal PreviousCompletionPercentage,
    decimal CompletionPercentageChange,
    int OutstandingExceptionChange);
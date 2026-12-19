namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementExceptionAnalyticsResponse(
    int TotalExceptions,
    int UnmatchedExceptions,
    int IgnoredExceptions,
    int ReinstatedExceptions,
    int PotentialSupplierPaymentExceptions,
    decimal PotentialSupplierPaymentAmount,
    int NormalAgingCount,
    int WarningAgingCount,
    int CriticalAgingCount,
    int OverdueAgingCount,
    int ResolvedExceptions,
    int OutstandingExceptions);
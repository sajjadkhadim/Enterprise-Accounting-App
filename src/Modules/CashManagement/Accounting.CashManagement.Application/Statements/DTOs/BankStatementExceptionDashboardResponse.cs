namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementExceptionDashboardResponse(
    Guid BankStatementId,
    string StatementNumber,
    Guid BankStatementLineId,
    int LineNumber,
    DateOnly TransactionDate,
    string Description,
    string? Reference,
    decimal Debit,
    decimal Credit,
    string CurrencyCode,
    string Status,
    string? IgnoreReason,
    Guid? ResolvedByUserId,
    DateTime? ResolvedAtUtc,
    int AgeInDays,
    string AgingLevel,
    Guid? SupplierPaymentId,
    string ExceptionType,
    bool PotentialSupplierPayment,
    decimal PotentialSupplierPaymentAmount);
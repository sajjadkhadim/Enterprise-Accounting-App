using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementLineResponse(
    Guid Id,
    Guid BankStatementId,
    int LineNumber,
    DateOnly TransactionDate,
    DateOnly? ValueDate,
    string Description,
    string? Reference,
    decimal Debit,
    decimal Credit,
    string CurrencyCode,
    BankStatementLineStatus Status,
    Guid? CashTransactionId,
    Guid? BankTransferId,
    DateTime CreatedAtUtc);
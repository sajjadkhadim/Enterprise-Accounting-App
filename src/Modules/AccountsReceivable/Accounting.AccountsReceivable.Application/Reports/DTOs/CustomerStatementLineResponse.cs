namespace Accounting.AccountsReceivable.Application.Reports.DTOs;

public sealed record CustomerStatementLineResponse(
    Guid TransactionId,
    DateOnly TransactionDate,
    string ReferenceNumber,
    string Description,
    string TransactionType,
    decimal Debit,
    decimal Credit,
    decimal RunningBalance);
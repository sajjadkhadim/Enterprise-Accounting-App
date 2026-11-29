namespace Accounting.AccountsReceivable.Domain.Reports.Models;

public sealed record CustomerStatementTransaction(
    Guid TransactionId,
    DateOnly TransactionDate,
    string ReferenceNumber,
    string Description,
    string TransactionType,
    decimal Debit,
    decimal Credit);
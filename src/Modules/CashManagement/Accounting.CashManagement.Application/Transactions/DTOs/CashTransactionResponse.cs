
using Accounting.CashManagement.Domain.Transactions.Enums;

namespace Accounting.CashManagement.Application.Transactions.DTOs;

public sealed record CashTransactionResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid BankAccountId,
    Guid CounterAccountId,
    string TransactionNumber,
    string? Reference,
    string Description,
    DateOnly TransactionDate,
    CashTransactionType TransactionType,
    CashTransactionStatus Status,
    decimal Amount,
    string CurrencyCode,
    Guid? JournalEntryId,
    Guid? ReversalJournalEntryId,
    DateTime CreatedAtUtc);

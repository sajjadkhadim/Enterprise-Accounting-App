
using Accounting.CashManagement.Domain.Transactions.Enums;

namespace Accounting.CashManagement.Application.Transactions.DTOs;

public sealed record CashTransactionListResponse(
    Guid Id,
    Guid BankAccountId,
    string TransactionNumber,
    string? Reference,
    string Description,
    DateOnly TransactionDate,
    CashTransactionType TransactionType,
    CashTransactionStatus Status,
    decimal Amount,
    string CurrencyCode,
    Guid? JournalEntryId);

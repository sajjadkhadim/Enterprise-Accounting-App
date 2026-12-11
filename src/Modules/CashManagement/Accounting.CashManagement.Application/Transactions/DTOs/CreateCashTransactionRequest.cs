
using Accounting.CashManagement.Domain.Transactions.Enums;

namespace Accounting.CashManagement.Application.Transactions.DTOs;

public sealed record CreateCashTransactionRequest(
    Guid BankAccountId,
    Guid CounterAccountId,
    string TransactionNumber,
    string? Reference,
    string Description,
    DateOnly TransactionDate,
    CashTransactionType TransactionType,
    decimal Amount,
    string CurrencyCode,
    string? SourceReferenceType = null,
    Guid? SourceReferenceId = null);

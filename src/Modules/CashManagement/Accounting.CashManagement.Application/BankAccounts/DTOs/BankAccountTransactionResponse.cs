namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record BankAccountTransactionResponse(
    Guid JournalEntryId,
    string JournalNumber,
    DateOnly JournalDate,
    string Description,
    decimal Debit,
    decimal Credit,
    decimal RunningBalance,
    string CurrencyCode,
    string Status);
namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record BankAccountBalanceResponse(
    Guid BankAccountId,
    string AccountName,
    string CurrencyCode,
    DateOnly AsOfDate,
    decimal OpeningBalance,
    decimal TotalDeposits,
    decimal TotalWithdrawals,
    decimal CurrentBalance);
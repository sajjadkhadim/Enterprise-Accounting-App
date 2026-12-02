namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record BankAccountStatementSummaryResponse(
    Guid BankAccountId,
    string AccountName,
    string CurrencyCode,
    DateOnly FromDate,
    DateOnly ToDate,
    decimal OpeningBalance,
    decimal TotalDeposits,
    decimal TotalWithdrawals,
    decimal ClosingBalance,
    int TotalTransactions,
    int DepositCount,
    int WithdrawalCount,
    decimal HighestTransactionAmount,
    decimal LowestTransactionAmount,
    decimal AverageTransactionAmount);
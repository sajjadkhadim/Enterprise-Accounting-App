namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record BankAccountTransactionListResponse(
    Guid BankAccountId,
    string AccountName,
    string CurrencyCode,
    int PageNumber,
    int PageSize,
    int TotalCount,
    IReadOnlyList<BankAccountTransactionResponse> Transactions);
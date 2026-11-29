namespace Accounting.AccountsReceivable.Application.Reports.DTOs;

public sealed record CustomerStatementResponse(
    Guid CustomerId,
    string CustomerCode,
    string CustomerName,
    string CurrencyCode,
    DateOnly FromDate,
    DateOnly ToDate,
    decimal OpeningBalance,
    IReadOnlyList<CustomerStatementLineResponse> Transactions,
    decimal TotalDebits,
    decimal TotalCredits,
    decimal ClosingBalance);

namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record CashPositionReportResponse(
    DateOnly AsOfDate,
    IReadOnlyList<CashPositionCurrencySummary> CurrencySummaries);

public sealed record CashPositionCurrencySummary(
    string CurrencyCode,
    decimal TotalOpeningBalance,
    decimal TotalInflows,
    decimal TotalOutflows,
    decimal TotalCashPosition,
    IReadOnlyList<BankAccountCashPositionSummary> BankAccounts);

public sealed record BankAccountCashPositionSummary(
    Guid BankAccountId,
    string AccountName,
    string AccountType,
    string Status,
    decimal OpeningBalance,
    decimal TotalInflows,
    decimal TotalOutflows,
    decimal CurrentBalance);


namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record CashFlowReportResponse(
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    IReadOnlyList<CashFlowCurrencySummary> CurrencySummaries);

public sealed record CashFlowCurrencySummary(
    string CurrencyCode,
    decimal OpeningBalance,
    decimal TotalInflows,
    decimal TotalOutflows,
    decimal NetCashMovement,
    decimal ClosingBalance,
    IReadOnlyList<CashFlowActivitySummary> Activities,
    IReadOnlyList<BankAccountCashFlowSummary> BankAccounts);

public sealed record BankAccountCashFlowSummary(
    Guid BankAccountId,
    string AccountName,
    string AccountType,
    decimal OpeningBalance,
    decimal TotalInflows,
    decimal TotalOutflows,
    decimal NetCashMovement,
    decimal ClosingBalance,
    IReadOnlyList<CashFlowActivitySummary> Activities);

public sealed record CashFlowActivitySummary(
    string Activity,
    decimal Inflows,
    decimal Outflows,
    decimal NetMovement);

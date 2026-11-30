
namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record CashFlowComparisonReportResponse(
    DateOnly CurrentPeriodStartDate,
    DateOnly CurrentPeriodEndDate,
    DateOnly ComparisonPeriodStartDate,
    DateOnly ComparisonPeriodEndDate,
    IReadOnlyList<CashFlowComparisonCurrencySummary> CurrencySummaries);

public sealed record CashFlowComparisonCurrencySummary(
    string CurrencyCode,
    decimal CurrentInflows,
    decimal ComparisonInflows,
    decimal InflowsChange,
    decimal CurrentOutflows,
    decimal ComparisonOutflows,
    decimal OutflowsChange,
    decimal CurrentNetMovement,
    decimal ComparisonNetMovement,
    decimal NetMovementChange,
    IReadOnlyList<BankAccountCashFlowComparisonSummary> BankAccounts);

public sealed record BankAccountCashFlowComparisonSummary(
    Guid BankAccountId,
    string AccountName,
    string AccountType,
    decimal CurrentInflows,
    decimal ComparisonInflows,
    decimal InflowsChange,
    decimal CurrentOutflows,
    decimal ComparisonOutflows,
    decimal OutflowsChange,
    decimal CurrentNetMovement,
    decimal ComparisonNetMovement,
    decimal NetMovementChange);

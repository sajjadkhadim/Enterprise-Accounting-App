
namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record MonthlyCashFlowReportResponse(
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    IReadOnlyList<MonthlyCashFlowSummary> Months);

public sealed record MonthlyCashFlowSummary(
    int Year,
    int Month,
    string MonthName,
    IReadOnlyList<CashFlowCurrencySummary> CurrencySummaries);

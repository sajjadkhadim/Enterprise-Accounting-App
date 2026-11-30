
namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public enum CashForecastGranularity
{
    Daily = 1,
    Weekly = 2,
    Monthly = 3
}

public sealed record CashForecastReportResponse(
    DateOnly AsOfDate,
    DateOnly ForecastEndDate,
    CashForecastGranularity Granularity,
    IReadOnlyList<CashForecastCurrencySummary> CurrencySummaries);

public sealed record CashForecastCurrencySummary(
    string CurrencyCode,
    decimal OpeningCashPosition,
    decimal ExpectedInflows,
    decimal ExpectedOutflows,
    decimal ExpectedNetMovement,
    decimal ForecastClosingCashPosition,
    IReadOnlyList<CashForecastBucket> ForecastBuckets);

public sealed record CashForecastBucket(
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    string PeriodLabel,
    decimal OpeningBalance,
    decimal ExpectedInflows,
    decimal ExpectedOutflows,
    decimal NetMovement,
    decimal ClosingBalance,
    IReadOnlyList<CashForecastItem> Items);

public sealed record CashForecastItem(
    DateOnly ExpectedDate,
    string SourceType,
    Guid SourceId,
    string Reference,
    string Description,
    decimal Amount,
    string CurrencyCode,
    string Direction);

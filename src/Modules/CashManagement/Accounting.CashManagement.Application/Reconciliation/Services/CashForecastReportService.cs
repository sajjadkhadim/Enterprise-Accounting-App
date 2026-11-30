
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Application.Reconciliation.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class CashForecastReportService
{
    private readonly CashPositionReportService _cashPositionReportService;
    private readonly ICashForecastDataProvider _forecastDataProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CashForecastReportService(
        CashPositionReportService cashPositionReportService,
        ICashForecastDataProvider forecastDataProvider,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _cashPositionReportService = cashPositionReportService;
        _forecastDataProvider = forecastDataProvider;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<CashForecastReportResponse> ExecuteAsync(
        Guid accountingBookId,
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CancellationToken cancellationToken = default,
        CashForecastGranularity granularity = CashForecastGranularity.Monthly)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (forecastEndDate <= asOfDate)
            throw new ArgumentException(
                "Forecast end date must be after the as-of date.");

        if (!Enum.IsDefined(granularity))
            throw new ArgumentException("Invalid forecast granularity.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new UnauthorizedAccessException(
                "Tenant and company contexts are required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var cashPosition = await _cashPositionReportService.ExecuteAsync(
            accountingBookId,
            asOfDate,
            null,
            cancellationToken);

        var receivables = await _forecastDataProvider
            .GetOutstandingReceivablesAsync(
                tenantId,
                companyId,
                accountingBookId,
                asOfDate,
                forecastEndDate,
                cancellationToken);

        var payables = await _forecastDataProvider
            .GetOutstandingPayablesAsync(
                tenantId,
                companyId,
                accountingBookId,
                asOfDate,
                forecastEndDate,
                cancellationToken);

        var currencyCodes = cashPosition.CurrencySummaries
            .Select(x => x.CurrencyCode)
            .Union(receivables.Select(x => x.CurrencyCode))
            .Union(payables.Select(x => x.CurrencyCode))
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        var periods = BuildForecastPeriods(
            asOfDate,
            forecastEndDate,
            granularity);

        var currencySummaries =
            new List<CashForecastCurrencySummary>();

        foreach (var currencyCode in currencyCodes)
        {
            var openingBalance = cashPosition.CurrencySummaries
                .Where(x => x.CurrencyCode == currencyCode)
                .Sum(x => x.TotalCashPosition);

            var currencyReceivables = receivables
                .Where(x => x.CurrencyCode == currencyCode)
                .ToList();

            var currencyPayables = payables
                .Where(x => x.CurrencyCode == currencyCode)
                .ToList();

            var items = currencyReceivables
                .Select(x => new CashForecastItem(
                    x.DueDate < asOfDate ? asOfDate : x.DueDate,
                    "CustomerInvoice",
                    x.SourceId,
                    x.Reference,
                    x.Description,
                    x.OutstandingAmount,
                    x.CurrencyCode,
                    "Inflow"))
                .Concat(currencyPayables.Select(x =>
                    new CashForecastItem(
                        x.DueDate < asOfDate ? asOfDate : x.DueDate,
                        "SupplierBill",
                        x.SourceId,
                        x.Reference,
                        x.Description,
                        x.OutstandingAmount,
                        x.CurrencyCode,
                        "Outflow")))
                .OrderBy(x => x.ExpectedDate)
                .ThenBy(x => x.SourceType)
                .ToList();

            var buckets = new List<CashForecastBucket>();
            var runningBalance = openingBalance;

            foreach (var period in periods)
            {
                var bucketItems = items
                    .Where(x =>
                        x.ExpectedDate >= period.StartDate &&
                        x.ExpectedDate <= period.EndDate)
                    .ToList();

                var inflows = bucketItems
                    .Where(x => x.Direction == "Inflow")
                    .Sum(x => x.Amount);

                var outflows = bucketItems
                    .Where(x => x.Direction == "Outflow")
                    .Sum(x => x.Amount);

                var netMovement = inflows - outflows;
                var closingBalance = runningBalance + netMovement;

                buckets.Add(new CashForecastBucket(
                    period.StartDate,
                    period.EndDate,
                    period.Label,
                    runningBalance,
                    inflows,
                    outflows,
                    netMovement,
                    closingBalance,
                    bucketItems));

                runningBalance = closingBalance;
            }

            var totalInflows = currencyReceivables
                .Sum(x => x.OutstandingAmount);

            var totalOutflows = currencyPayables
                .Sum(x => x.OutstandingAmount);

            currencySummaries.Add(
                new CashForecastCurrencySummary(
                    currencyCode,
                    openingBalance,
                    totalInflows,
                    totalOutflows,
                    totalInflows - totalOutflows,
                    runningBalance,
                    buckets));
        }

        return new CashForecastReportResponse(
            asOfDate,
            forecastEndDate,
            granularity,
            currencySummaries);
    }

    private static List<ForecastPeriod> BuildForecastPeriods(
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CashForecastGranularity granularity)
    {
        var periods = new List<ForecastPeriod>();
        var currentStart = asOfDate;

        while (currentStart <= forecastEndDate)
        {
            DateOnly currentEnd;

            switch (granularity)
            {
                case CashForecastGranularity.Daily:
                    currentEnd = currentStart;
                    break;

                case CashForecastGranularity.Weekly:
                    var daysUntilSunday =
                        7 - (int)currentStart.DayOfWeek;

                    currentEnd = currentStart.AddDays(daysUntilSunday);
                    break;

                case CashForecastGranularity.Monthly:
                    var firstDayOfNextMonth = new DateOnly(
                        currentStart.Year,
                        currentStart.Month,
                        1).AddMonths(1);

                    currentEnd = firstDayOfNextMonth.AddDays(-1);
                    break;

                default:
                    throw new ArgumentException(
                        "Unsupported forecast granularity.");
            }

            if (currentEnd > forecastEndDate)
                currentEnd = forecastEndDate;

            var label = granularity switch
            {
                CashForecastGranularity.Daily =>
                    currentStart.ToString("yyyy-MM-dd"),

                CashForecastGranularity.Weekly =>
                    $"{currentStart:yyyy-MM-dd} - {currentEnd:yyyy-MM-dd}",

                CashForecastGranularity.Monthly =>
                    currentStart.ToString("yyyy-MM"),

                _ => throw new ArgumentException(
                    "Unsupported forecast granularity.")
            };

            periods.Add(new ForecastPeriod(
                currentStart,
                currentEnd,
                label));

            currentStart = currentEnd.AddDays(1);
        }

        return periods;
    }

    private sealed record ForecastPeriod(
        DateOnly StartDate,
        DateOnly EndDate,
        string Label);
}

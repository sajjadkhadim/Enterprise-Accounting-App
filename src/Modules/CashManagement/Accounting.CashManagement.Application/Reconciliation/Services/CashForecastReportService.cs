using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Application.Reconciliation.Interfaces;
using Accounting.CashManagement.Domain.Forecasting.Enums;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class CashForecastReportService
{
    private readonly CashPositionReportService _cashPositionReportService;
    private readonly ICashForecastDataProvider _forecastDataProvider;
    private readonly IForecastAdjustmentRepository _forecastAdjustmentRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CashForecastReportService(
        CashPositionReportService cashPositionReportService,
        ICashForecastDataProvider forecastDataProvider,
        IForecastAdjustmentRepository forecastAdjustmentRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _cashPositionReportService = cashPositionReportService;
        _forecastDataProvider = forecastDataProvider;
        _forecastAdjustmentRepository = forecastAdjustmentRepository;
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
            throw new ArgumentException("Accounting book ID is required.");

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

        var adjustments = await _forecastAdjustmentRepository.GetApprovedAsync(
            tenantId,
            companyId,
            accountingBookId,
            asOfDate,
            forecastEndDate,
            cancellationToken);

        var currencyCodes = cashPosition.CurrencySummaries
            .Select(x => x.CurrencyCode)
            .Concat(receivables.Select(x => x.CurrencyCode))
            .Concat(payables.Select(x => x.CurrencyCode))
            .Concat(adjustments.Select(x => x.CurrencyCode))
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        var periods = BuildForecastPeriods(
            asOfDate,
            forecastEndDate,
            granularity);

        var currencySummaries = new List<CashForecastCurrencySummary>();

        foreach (var currencyCode in currencyCodes)
        {
            var openingBalance = cashPosition.CurrencySummaries
                .Where(x => x.CurrencyCode == currencyCode)
                .Sum(x => x.TotalCashPosition);

            var items = new List<CashForecastItem>();

            items.AddRange(receivables
                .Where(x => x.CurrencyCode == currencyCode)
                .Select(x => new CashForecastItem(
                    x.DueDate < asOfDate ? asOfDate : x.DueDate,
                    "CustomerInvoice",
                    x.SourceId,
                    x.Reference,
                    x.Description,
                    x.OutstandingAmount,
                    x.CurrencyCode,
                    "Inflow")));

            items.AddRange(payables
                .Where(x => x.CurrencyCode == currencyCode)
                .Select(x => new CashForecastItem(
                    x.DueDate < asOfDate ? asOfDate : x.DueDate,
                    "SupplierBill",
                    x.SourceId,
                    x.Reference,
                    x.Description,
                    x.OutstandingAmount,
                    x.CurrencyCode,
                    "Outflow")));

            items.AddRange(adjustments
                .Where(x => x.CurrencyCode == currencyCode)
                .Select(x => new CashForecastItem(
                    x.ExpectedDate < asOfDate ? asOfDate : x.ExpectedDate,
                    "ForecastAdjustment",
                    x.Id,
                    x.Reference,
                    x.Description,
                    x.Amount,
                    x.CurrencyCode,
                    x.AdjustmentType == ForecastAdjustmentType.ExpectedReceipt
                        ? "Inflow"
                        : "Outflow")));

            var buckets = new List<CashForecastBucket>();
            var runningBalance = openingBalance;

            foreach (var period in periods)
            {
                var periodItems = items
                    .Where(x =>
                        x.ExpectedDate >= period.StartDate &&
                        x.ExpectedDate <= period.EndDate)
                    .OrderBy(x => x.ExpectedDate)
                    .ThenBy(x => x.Reference)
                    .ToList();

                var inflows = periodItems
                    .Where(x => x.Direction == "Inflow")
                    .Sum(x => x.Amount);

                var outflows = periodItems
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
                    periodItems));

                runningBalance = closingBalance;
            }

            currencySummaries.Add(new CashForecastCurrencySummary(
                currencyCode,
                openingBalance,
                buckets.Sum(x => x.ExpectedInflows),
                buckets.Sum(x => x.ExpectedOutflows),
                buckets.Sum(x => x.NetMovement),
                runningBalance,
                buckets));
        }

        return new CashForecastReportResponse(
            asOfDate,
            forecastEndDate,
            granularity,
            currencySummaries);
    }

    private static IReadOnlyList<ForecastPeriod> BuildForecastPeriods(
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CashForecastGranularity granularity)
    {
        var periods = new List<ForecastPeriod>();
        var currentStart = asOfDate;

        while (currentStart <= forecastEndDate)
        {
            DateOnly currentEnd;
            string label;

            switch (granularity)
            {
                case CashForecastGranularity.Daily:
                    currentEnd = currentStart;
                    label = currentStart.ToString("yyyy-MM-dd");
                    break;

                case CashForecastGranularity.Weekly:
                    var daysUntilSunday =
                        7 - (int)currentStart.DayOfWeek;

                    currentEnd = currentStart.AddDays(daysUntilSunday);

                    if (currentEnd > forecastEndDate)
                        currentEnd = forecastEndDate;

                    label =
                        $"{currentStart:yyyy-MM-dd} - {currentEnd:yyyy-MM-dd}";
                    break;

                case CashForecastGranularity.Monthly:
                    currentEnd = new DateOnly(
                        currentStart.Year,
                        currentStart.Month,
                        DateTime.DaysInMonth(
                            currentStart.Year,
                            currentStart.Month));

                    if (currentEnd > forecastEndDate)
                        currentEnd = forecastEndDate;

                    label = currentStart.ToString("yyyy-MM");
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(granularity));
            }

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
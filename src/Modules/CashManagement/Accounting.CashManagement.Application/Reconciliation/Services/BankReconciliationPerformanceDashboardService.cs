using Accounting.CashManagement.Application.Reconciliation.DTOs;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankReconciliationPerformanceDashboardService
{
    private readonly BankReconciliationDashboardService _dashboardService;
    private readonly BankReconciliationMonthlyTrendService _monthlyTrendService;
    private readonly BankAccountMonthlyReconciliationTrendService
        _bankAccountMonthlyTrendService;

    public BankReconciliationPerformanceDashboardService(
        BankReconciliationDashboardService dashboardService,
        BankReconciliationMonthlyTrendService monthlyTrendService,
        BankAccountMonthlyReconciliationTrendService bankAccountMonthlyTrendService)
    {
        _dashboardService = dashboardService;
        _monthlyTrendService = monthlyTrendService;
        _bankAccountMonthlyTrendService = bankAccountMonthlyTrendService;
    }

    public async Task<BankReconciliationPerformanceDashboardResponse>
        ExecuteAsync(
            Guid accountingBookId,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (fromDate > toDate)
            throw new ArgumentException(
                "From date cannot be after to date.");

        var summary = await _dashboardService.ExecuteAsync(
            accountingBookId,
            null,
            fromDate,
            toDate,
            cancellationToken);

        var monthlyTrends = await _monthlyTrendService.ExecuteAsync(
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        var bankAccountMonthlyTrends =
            await _bankAccountMonthlyTrendService.ExecuteAsync(
                accountingBookId,
                fromDate,
                toDate,
                cancellationToken);

        var bankAccountRankings = summary.BankAccountSummaries
            .OrderByDescending(x => x.ReconciliationPercentage)
            .ThenByDescending(x => x.MatchedLines)
            .ThenBy(x => x.AccountName)
            .ToList();

        return new BankReconciliationPerformanceDashboardResponse(
            summary,
            bankAccountRankings,
            monthlyTrends,
            bankAccountMonthlyTrends);
    }
}

using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class BankStatementExceptionAnalyticsService
{
    private readonly BankStatementExceptionDashboardService _dashboardService;

    public BankStatementExceptionAnalyticsService(
        BankStatementExceptionDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<BankStatementExceptionAnalyticsResponse> ExecuteAsync(
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default)
    {
        var exceptions = await _dashboardService.ExecuteAsync(
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            null,
            cancellationToken);

        var totalExceptions = exceptions.Count;

        var unmatchedExceptions = exceptions.Count(x =>
            x.Status == "Unmatched");

        var ignoredExceptions = exceptions.Count(x =>
            x.Status == "Ignored");

        var reinstatedExceptions = exceptions.Count(x =>
            x.Status == "Reinstated");

        var potentialSupplierPaymentExceptions = exceptions.Count(x =>
            x.PotentialSupplierPayment);

        var potentialSupplierPaymentAmount = exceptions
            .Where(x => x.PotentialSupplierPayment)
            .Sum(x => x.PotentialSupplierPaymentAmount);

        var normalAgingCount = exceptions.Count(x =>
            x.AgingLevel == "Normal");

        var warningAgingCount = exceptions.Count(x =>
            x.AgingLevel == "Warning");

        var criticalAgingCount = exceptions.Count(x =>
            x.AgingLevel == "Critical");

        var overdueAgingCount = exceptions.Count(x =>
            x.AgingLevel == "Overdue");

        var resolvedExceptions = ignoredExceptions;

        var outstandingExceptions =
            unmatchedExceptions + reinstatedExceptions;

        return new BankStatementExceptionAnalyticsResponse(
            totalExceptions,
            unmatchedExceptions,
            ignoredExceptions,
            reinstatedExceptions,
            potentialSupplierPaymentExceptions,
            potentialSupplierPaymentAmount,
            normalAgingCount,
            warningAgingCount,
            criticalAgingCount,
            overdueAgingCount,
            resolvedExceptions,
            outstandingExceptions);
    }
}

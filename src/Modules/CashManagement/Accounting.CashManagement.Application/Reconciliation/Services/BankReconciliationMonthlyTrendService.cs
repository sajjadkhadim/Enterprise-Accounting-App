using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankReconciliationMonthlyTrendService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankReconciliationMonthlyTrendService(
        IBankStatementRepository statementRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _statementRepository = statementRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankReconciliationMonthlyTrendResponse>>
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

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts must be established.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var statements =
            await _statementRepository.GetForReconciliationReportAsync(
                tenantId,
                companyId,
                accountingBookId,
                null,
                fromDate,
                toDate,
                cancellationToken);

        var results = new List<BankReconciliationMonthlyTrendResponse>();

        var currentMonth = new DateOnly(
            fromDate.Year,
            fromDate.Month,
            1);

        var finalMonth = new DateOnly(
            toDate.Year,
            toDate.Month,
            1);

        while (currentMonth <= finalMonth)
        {
            var monthStart = currentMonth;
            var monthEnd = currentMonth.AddMonths(1).AddDays(-1);

            var periodStart = monthStart < fromDate
                ? fromDate
                : monthStart;

            var periodEnd = monthEnd > toDate
                ? toDate
                : monthEnd;

            var monthlyStatements = statements
                .Where(x =>
                    x.PeriodStartDate <= periodEnd &&
                    x.PeriodEndDate >= periodStart)
                .ToList();

            var activeStatements = monthlyStatements
                .Where(x => x.Status != BankStatementStatus.Cancelled)
                .ToList();

            var reconciled = monthlyStatements.Count(x =>
                x.Status == BankStatementStatus.Reconciled);

            var partiallyReconciled = monthlyStatements.Count(x =>
                x.Status == BankStatementStatus.PartiallyReconciled);

            var matchedLines = activeStatements.Sum(x =>
                x.Lines.Count(line =>
                    line.Status == BankStatementLineStatus.Matched ||
                    line.Status == BankStatementLineStatus.Reconciled));

            var unmatchedLines = activeStatements.Sum(x =>
                x.Lines.Count(line =>
                    line.Status == BankStatementLineStatus.Unmatched));

            var ignoredLines = activeStatements.Sum(x =>
                x.Lines.Count(line =>
                    line.Status == BankStatementLineStatus.Ignored));

            var completionPercentage = activeStatements.Count == 0
                ? 0m
                : decimal.Round(
                    reconciled * 100m / activeStatements.Count,
                    2);

            results.Add(
                new BankReconciliationMonthlyTrendResponse(
                    monthStart,
                    monthEnd,
                    monthlyStatements.Count,
                    reconciled,
                    partiallyReconciled,
                    monthlyStatements.Count(x =>
                        x.Status == BankStatementStatus.Cancelled),
                    matchedLines,
                    unmatchedLines,
                    ignoredLines,
                    completionPercentage,
                    unmatchedLines));

            currentMonth = currentMonth.AddMonths(1);
        }

        return results;
    }
}
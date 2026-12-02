using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankAccountMonthlyReconciliationTrendService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountMonthlyReconciliationTrendService(
        IBankAccountRepository bankAccountRepository,
        IBankStatementRepository statementRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _bankAccountRepository = bankAccountRepository;
        _statementRepository = statementRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankAccountMonthlyReconciliationTrendResponse>>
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

        var bankAccounts = await _bankAccountRepository.SearchAsync(
            tenantId,
            companyId,
            accountingBookId,
            null,
            cancellationToken);

        var statements =
            await _statementRepository.GetForReconciliationReportAsync(
                tenantId,
                companyId,
                accountingBookId,
                null,
                fromDate,
                toDate,
                cancellationToken);

        var results =
            new List<BankAccountMonthlyReconciliationTrendResponse>();

        var currentMonth = new DateOnly(fromDate.Year, fromDate.Month, 1);
        var finalMonth = new DateOnly(toDate.Year, toDate.Month, 1);

        while (currentMonth <= finalMonth)
        {
            var monthStart = currentMonth;
            var monthEnd = currentMonth.AddMonths(1).AddDays(-1);

            var periodStart = monthStart < fromDate ? fromDate : monthStart;
            var periodEnd = monthEnd > toDate ? toDate : monthEnd;

            foreach (var bankAccount in bankAccounts)
            {
                var monthlyStatements = statements
                    .Where(x =>
                        x.BankAccountId == bankAccount.Id &&
                        x.PeriodStartDate <= periodEnd &&
                        x.PeriodEndDate >= periodStart &&
                        x.Status != BankStatementStatus.Cancelled)
                    .ToList();

                var reconciledStatements = monthlyStatements.Count(x =>
                    x.Status == BankStatementStatus.Reconciled);

                var partiallyReconciledStatements = monthlyStatements.Count(x =>
                    x.Status == BankStatementStatus.PartiallyReconciled);

                var matchedLines = monthlyStatements.Sum(x =>
                    x.Lines.Count(line =>
                        line.Status == BankStatementLineStatus.Matched ||
                        line.Status == BankStatementLineStatus.Reconciled));

                var unmatchedLines = monthlyStatements.Sum(x =>
                    x.Lines.Count(line =>
                        line.Status == BankStatementLineStatus.Unmatched));

                var ignoredLines = monthlyStatements.Sum(x =>
                    x.Lines.Count(line =>
                        line.Status == BankStatementLineStatus.Ignored));

                var completionPercentage = monthlyStatements.Count == 0
                    ? 0m
                    : decimal.Round(
                        reconciledStatements * 100m /
                        monthlyStatements.Count,
                        2);

                results.Add(
                    new BankAccountMonthlyReconciliationTrendResponse(
                        bankAccount.Id,
                        bankAccount.AccountName,
                        bankAccount.CurrencyCode,
                        monthStart,
                        monthEnd,
                        monthlyStatements.Count,
                        reconciledStatements,
                        partiallyReconciledStatements,
                        matchedLines,
                        unmatchedLines,
                        ignoredLines,
                        completionPercentage,
                        unmatchedLines));
            }

            currentMonth = currentMonth.AddMonths(1);
        }

        return results;
    }
}
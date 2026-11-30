using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankReconciliationDashboardService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankReconciliationDashboardService(
        IBankStatementRepository statementRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _statementRepository = statementRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<BankReconciliationDashboardResponse> ExecuteAsync(
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book ID is required.",
                nameof(accountingBookId));

        if (bankAccountId.HasValue && bankAccountId.Value == Guid.Empty)
            throw new ArgumentException(
                "Bank account ID cannot be empty.",
                nameof(bankAccountId));

        if (periodStartDate.HasValue &&
            periodEndDate.HasValue &&
            periodStartDate.Value > periodEndDate.Value)
        {
            throw new ArgumentException(
                "Period start date cannot be after period end date.");
        }

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts must be established.");

        var statements =
            await _statementRepository.GetForReconciliationReportAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                bankAccountId,
                periodStartDate,
                periodEndDate,
                cancellationToken);

        var totalStatements = statements.Count;

        var reconciledStatements = statements.Count(x =>
            x.Status == BankStatementStatus.Reconciled);

        var partiallyReconciledStatements = statements.Count(x =>
            x.Status == BankStatementStatus.PartiallyReconciled);

        var unreconciledStatements = statements.Count(x =>
            x.Status == BankStatementStatus.Draft ||
            x.Status == BankStatementStatus.Imported);

        var cancelledStatements = statements.Count(x =>
            x.Status == BankStatementStatus.Cancelled);

        var activeStatements = statements
            .Where(x => x.Status != BankStatementStatus.Cancelled)
            .ToList();

        var totalLines = activeStatements.Sum(x => x.Lines.Count);

        var matchedLines = activeStatements.Sum(x =>
            x.Lines.Count(line =>
                line.Status == BankStatementLineStatus.Matched ||
                line.Status == BankStatementLineStatus.Reconciled));

        var unmatchedLines = activeStatements.Sum(x =>
            x.Lines.Count(line =>
                line.Status == BankStatementLineStatus.Unmatched));

        var reconciledLines = activeStatements.Sum(x =>
            x.Lines.Count(line =>
                line.Status == BankStatementLineStatus.Reconciled));

        var ignoredLines = activeStatements.Sum(x =>
            x.Lines.Count(line =>
                line.Status == BankStatementLineStatus.Ignored));

        var reconciliationCompletionPercentage =
            activeStatements.Count == 0
                ? 0m
                : decimal.Round(
                    reconciledStatements * 100m / activeStatements.Count,
                    2);

        var currencySummaries = activeStatements
            .GroupBy(x => x.CurrencyCode)
            .Select(group =>
            {
                var statementData = group.Select(statement =>
                {
                    var calculatedClosingBalance = decimal.Round(
                        statement.OpeningBalance +
                        statement.Lines.Sum(line => line.Debit) -
                        statement.Lines.Sum(line => line.Credit),
                        2);

                    var difference = decimal.Round(
                        statement.ClosingBalance -
                        calculatedClosingBalance,
                        2);

                    return new
                    {
                        statement.OpeningBalance,
                        statement.ClosingBalance,
                        CalculatedClosingBalance = calculatedClosingBalance,
                        Difference = difference
                    };
                }).ToList();

                return new BankReconciliationCurrencySummary(
                    group.Key,
                    statementData.Sum(x => x.OpeningBalance),
                    statementData.Sum(x => x.ClosingBalance),
                    statementData.Sum(x => x.CalculatedClosingBalance),
                    statementData.Sum(x => Math.Abs(x.Difference)),
                    group.Count());
            })
            .OrderBy(x => x.CurrencyCode)
            .ToList();

        return new BankReconciliationDashboardResponse(
            totalStatements,
            reconciledStatements,
            partiallyReconciledStatements,
            unreconciledStatements,
            cancelledStatements,
            totalLines,
            matchedLines,
            unmatchedLines,
            reconciledLines,
            ignoredLines,
            reconciliationCompletionPercentage,
            currencySummaries);
    }
}
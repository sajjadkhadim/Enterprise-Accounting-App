using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Statements.Models;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankReconciliationDashboardService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankReconciliationDashboardService(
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

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var statements =
            await _statementRepository.GetForReconciliationReportAsync(
                tenantId,
                companyId,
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

        var supplierPaymentMatchedLines = activeStatements.Sum(x =>
            x.Lines.Count(line =>
                line.SupplierPaymentId.HasValue &&
                (line.Status == BankStatementLineStatus.Matched ||
                 line.Status == BankStatementLineStatus.Reconciled)));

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

        var bankAccounts = await _bankAccountRepository.SearchAsync(
            tenantId,
            companyId,
            accountingBookId,
            null,
            cancellationToken);

        var selectedAccounts = bankAccountId.HasValue
            ? bankAccounts.Where(x => x.Id == bankAccountId.Value).ToList()
            : bankAccounts.ToList();

        var bankAccountSummaries =
            new List<BankAccountReconciliationSummaryResponse>();

        var totalPotentialSupplierPaymentLines = 0;

        foreach (var account in selectedAccounts)
        {
            var accountStatements = activeStatements
                .Where(x => x.BankAccountId == account.Id)
                .ToList();

            var lines = accountStatements
                .SelectMany(x => x.Lines)
                .ToList();

            var accountMatchedLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Matched ||
                x.Status == BankStatementLineStatus.Reconciled);

            var accountSupplierPaymentMatchedLines = lines.Count(x =>
                x.SupplierPaymentId.HasValue &&
                (x.Status == BankStatementLineStatus.Matched ||
                 x.Status == BankStatementLineStatus.Reconciled));

            var accountPotentialSupplierPaymentLines = 0;

            var candidateCache =
                new Dictionary<(string CurrencyCode, DateOnly StartDate, DateOnly EndDate),
                    IReadOnlyList<SupplierPaymentMatchData>>();

            foreach (var statement in accountStatements)
            {
                foreach (var line in statement.Lines)
                {
                    if (line.Status != BankStatementLineStatus.Unmatched ||
                        line.Credit <= 0 ||
                        line.SupplierPaymentId.HasValue)
                    {
                        continue;
                    }

                    var cacheKey = (
                        line.CurrencyCode,
                        statement.PeriodStartDate,
                        statement.PeriodEndDate);

                    if (!candidateCache.TryGetValue(
                            cacheKey,
                            out var candidates))
                    {
                        candidates =
                            await _statementRepository
                                .GetSupplierPaymentCandidatesAsync(
                                    tenantId,
                                    companyId,
                                    accountingBookId,
                                    account.Id,
                                    line.CurrencyCode,
                                    statement.PeriodStartDate,
                                    statement.PeriodEndDate,
                                    cancellationToken);

                        candidateCache[cacheKey] = candidates;
                    }

                    if (candidates.Any(payment =>
                        payment.Amount == line.Credit &&
                        payment.CurrencyCode == line.CurrencyCode &&
                        payment.PaymentDate == line.TransactionDate))
                    {
                        accountPotentialSupplierPaymentLines++;
                    }
                }
            }

            totalPotentialSupplierPaymentLines += accountPotentialSupplierPaymentLines;

            var accountUnmatchedLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Unmatched);

            var accountIgnoredLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Ignored);

            var eligibleLines = lines.Count - accountIgnoredLines;

            var percentage = eligibleLines == 0
                ? 0m
                : decimal.Round(
                    accountMatchedLines * 100m / eligibleLines,
                    2);

            var lastReconciledDate = accountStatements
                .Where(x => x.Status == BankStatementStatus.Reconciled)
                .Select(x => (DateOnly?)x.StatementDate)
                .Max();

            bankAccountSummaries.Add(
                new BankAccountReconciliationSummaryResponse(
                    account.Id,
                    account.AccountName,
                    account.CurrencyCode,
                    lastReconciledDate,
                    lines.Count,
                    accountMatchedLines,
                    accountSupplierPaymentMatchedLines,
                    accountPotentialSupplierPaymentLines,
                    accountUnmatchedLines,
                    accountIgnoredLines,
                    percentage,
                    accountUnmatchedLines));
        }

        var orderedBankAccountSummaries = bankAccountSummaries
            .OrderBy(x => x.AccountName)
            .ThenBy(x => x.CurrencyCode)
            .ToList();

        return new BankReconciliationDashboardResponse(
            totalStatements,
            reconciledStatements,
            partiallyReconciledStatements,
            unreconciledStatements,
            cancelledStatements,
            totalLines,
            matchedLines,
            supplierPaymentMatchedLines,
            totalPotentialSupplierPaymentLines,
            unmatchedLines,
            reconciledLines,
            ignoredLines,
            reconciliationCompletionPercentage,
            currencySummaries,
            unmatchedLines,
            orderedBankAccountSummaries);
    }
}
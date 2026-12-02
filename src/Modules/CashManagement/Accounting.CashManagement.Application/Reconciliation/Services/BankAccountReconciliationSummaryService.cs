using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankAccountReconciliationSummaryService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountReconciliationSummaryService(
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

    public async Task<IReadOnlyList<BankAccountReconciliationSummaryResponse>>
        ExecuteAsync(
            Guid accountingBookId,
            DateOnly? periodStartDate = null,
            DateOnly? periodEndDate = null,
            CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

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

        var bankAccounts = await _bankAccountRepository.SearchAsync(
            tenantId,
            companyId,
            accountingBookId,
            null,
            cancellationToken);

        var statements = await _statementRepository.GetForReconciliationReportAsync(
            tenantId,
            companyId,
            accountingBookId,
            null,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        var activeStatements = statements
            .Where(x => x.Status != BankStatementStatus.Cancelled)
            .ToList();

        var results = new List<BankAccountReconciliationSummaryResponse>();

        foreach (var account in bankAccounts)
        {
            var accountStatements = activeStatements
                .Where(x => x.BankAccountId == account.Id)
                .ToList();

            var lines = accountStatements
                .SelectMany(x => x.Lines)
                .ToList();

            var matchedLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Matched ||
                x.Status == BankStatementLineStatus.Reconciled);

            var unmatchedLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Unmatched);

            var ignoredLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Ignored);

            var eligibleLines = lines.Count - ignoredLines;

            var percentage = eligibleLines == 0
                ? 0m
                : decimal.Round(
                    matchedLines * 100m / eligibleLines,
                    2);

            var lastReconciledDate = accountStatements
                .Where(x => x.Status == BankStatementStatus.Reconciled)
                .Select(x => (DateOnly?)x.StatementDate)
                .Max();

            results.Add(new BankAccountReconciliationSummaryResponse(
                account.Id,
                account.AccountName,
                account.CurrencyCode,
                lastReconciledDate,
                lines.Count,
                matchedLines,
                unmatchedLines,
                ignoredLines,
                percentage,
                unmatchedLines));
        }

        return results
            .OrderBy(x => x.AccountName)
            .ThenBy(x => x.CurrencyCode)
            .ToList();
    }
}
using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class BankAccountReconciliationOverviewService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IBankStatementRepository _bankStatementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountReconciliationOverviewService(
        IBankAccountRepository bankAccountRepository,
        IBankStatementRepository bankStatementRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _bankAccountRepository = bankAccountRepository;
        _bankStatementRepository = bankStatementRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<BankAccountReconciliationOverviewResponse> ExecuteAsync(
        Guid bankAccountId,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            throw new ArgumentException(
                "From date cannot be after to date.");
        }

        if (!_tenantContext.HasTenant)
            throw new InvalidOperationException("Tenant context is required.");

        if (!_companyContext.HasCompany)
            throw new InvalidOperationException("Company context is required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var bankAccount = await _bankAccountRepository.GetByIdAsync(
            bankAccountId,
            tenantId,
            companyId,
            cancellationToken);

        if (bankAccount is null || bankAccount.CompanyId != companyId)
            throw new KeyNotFoundException("Bank account was not found.");

        var statements = await _bankStatementRepository.GetForReconciliationReportAsync(
            tenantId,
            companyId,
            bankAccount.AccountingBookId,
            bankAccountId,
            fromDate,
            toDate,
            cancellationToken);

        var activeStatements = statements
            .Where(statement =>
                statement.Status != BankStatementStatus.Cancelled)
            .ToList();

        var lines = activeStatements
            .SelectMany(statement => statement.Lines)
            .ToList();

        var matchedLines = lines.Count(line =>
            line.Status == BankStatementLineStatus.Matched ||
            line.Status == BankStatementLineStatus.Reconciled);

        var unmatchedLines = lines.Count(line =>
            line.Status == BankStatementLineStatus.Unmatched);

        var ignoredLines = lines.Count(line =>
            line.Status == BankStatementLineStatus.Ignored);

        var eligibleLines = lines.Count - ignoredLines;

        var reconciliationPercentage = eligibleLines == 0
            ? 0m
            : decimal.Round(
                matchedLines * 100m / eligibleLines,
                2);

        var lastReconciledStatementDate = activeStatements
            .Where(statement =>
                statement.Status == BankStatementStatus.Reconciled ||
                statement.Status == BankStatementStatus.PartiallyReconciled)
            .Select(statement => (DateOnly?)statement.StatementDate)
            .Max();

        return new BankAccountReconciliationOverviewResponse(
            bankAccount.Id,
            bankAccount.AccountName,
            bankAccount.CurrencyCode,
            lastReconciledStatementDate,
            lines.Count,
            matchedLines,
            unmatchedLines,
            ignoredLines,
            reconciliationPercentage,
            unmatchedLines);
    }
}
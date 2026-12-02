using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankReconciliationPeriodComparisonService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankReconciliationPeriodComparisonService(
        IBankStatementRepository statementRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _statementRepository = statementRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<BankReconciliationPeriodComparisonResponse> ExecuteAsync(
        Guid accountingBookId,
        DateOnly currentPeriodStart,
        DateOnly currentPeriodEnd,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book ID is required.",
                nameof(accountingBookId));

        if (currentPeriodStart > currentPeriodEnd)
            throw new ArgumentException(
                "Period start date cannot be after period end date.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts must be established.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var periodLength = currentPeriodEnd.DayNumber -
                           currentPeriodStart.DayNumber + 1;

        var previousPeriodEnd = currentPeriodStart.AddDays(-1);
        var previousPeriodStart = previousPeriodEnd.AddDays(
            -(periodLength - 1));

        var currentStatements =
            await _statementRepository.GetForReconciliationReportAsync(
                tenantId,
                companyId,
                accountingBookId,
                null,
                currentPeriodStart,
                currentPeriodEnd,
                cancellationToken);

        var previousStatements =
            await _statementRepository.GetForReconciliationReportAsync(
                tenantId,
                companyId,
                accountingBookId,
                null,
                previousPeriodStart,
                previousPeriodEnd,
                cancellationToken);

        var current = CalculateMetrics(currentStatements);
        var previous = CalculateMetrics(previousStatements);

        return new BankReconciliationPeriodComparisonResponse(
            currentPeriodStart,
            currentPeriodEnd,
            previousPeriodStart,
            previousPeriodEnd,
            current.TotalStatements,
            previous.TotalStatements,
            current.ReconciledStatements,
            previous.ReconciledStatements,
            current.MatchedLines,
            previous.MatchedLines,
            current.UnmatchedLines,
            previous.UnmatchedLines,
            current.CompletionPercentage,
            previous.CompletionPercentage,
            decimal.Round(
                current.CompletionPercentage -
                previous.CompletionPercentage,
                2),
            current.UnmatchedLines - previous.UnmatchedLines);
    }

    private static ReconciliationMetrics CalculateMetrics(
        IReadOnlyList<Domain.Statements.Entities.BankStatement> statements)
    {
        var activeStatements = statements
            .Where(x => x.Status != BankStatementStatus.Cancelled)
            .ToList();

        var reconciledStatements = statements.Count(x =>
            x.Status == BankStatementStatus.Reconciled);

        var matchedLines = activeStatements.Sum(x =>
            x.Lines.Count(line =>
                line.Status == BankStatementLineStatus.Matched ||
                line.Status == BankStatementLineStatus.Reconciled));

        var unmatchedLines = activeStatements.Sum(x =>
            x.Lines.Count(line =>
                line.Status == BankStatementLineStatus.Unmatched));

        var completionPercentage = activeStatements.Count == 0
            ? 0m
            : decimal.Round(
                reconciledStatements * 100m / activeStatements.Count,
                2);

        return new ReconciliationMetrics(
            statements.Count,
            reconciledStatements,
            matchedLines,
            unmatchedLines,
            completionPercentage);
    }

    private sealed record ReconciliationMetrics(
        int TotalStatements,
        int ReconciledStatements,
        int MatchedLines,
        int UnmatchedLines,
        decimal CompletionPercentage);
}
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.Reconciliation.Interfaces;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Statements.Models;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankReconciliationReportService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IBankReconciliationAuditLogRepository _auditLogRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankReconciliationReportService(
        IBankStatementRepository statementRepository,
        IBankReconciliationAuditLogRepository auditLogRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _statementRepository = statementRepository;
        _auditLogRepository = auditLogRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankReconciliationReportResponse>>
        ExecuteAsync(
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

        if (statements.Count == 0)
            return Array.Empty<BankReconciliationReportResponse>();

        var statementIds = statements.Select(x => x.Id).ToArray();

        var reconciliationDates =
            await _auditLogRepository.GetLatestReconciliationDatesAsync(
                statementIds,
                tenantId,
                companyId,
                cancellationToken);

        var candidateCache =
            new Dictionary<
                (Guid BankAccountId, string CurrencyCode, DateOnly StartDate, DateOnly EndDate),
                IReadOnlyList<SupplierPaymentMatchData>>();

        var results = new List<BankReconciliationReportResponse>();

        foreach (var statement in statements)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var lines = statement.Lines;

            var totalDebit = lines.Sum(x => x.Debit);
            var totalCredit = lines.Sum(x => x.Credit);

            var calculatedClosingBalance = decimal.Round(
                statement.OpeningBalance + totalDebit - totalCredit,
                2);

            var difference = decimal.Round(
                statement.ClosingBalance - calculatedClosingBalance,
                2);

            var matchedLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Matched ||
                x.Status == BankStatementLineStatus.Reconciled);

            var supplierPaymentMatchedLines = lines.Count(x =>
                x.SupplierPaymentId.HasValue &&
                (x.Status == BankStatementLineStatus.Matched ||
                 x.Status == BankStatementLineStatus.Reconciled));

            var potentialSupplierPaymentLines = 0;

            if (statement.Status != BankStatementStatus.Cancelled)
            {
                var unmatchedCreditLines = lines
                    .Where(line =>
                        line.Status == BankStatementLineStatus.Unmatched &&
                        line.Credit > 0 &&
                        !line.SupplierPaymentId.HasValue)
                    .ToList();

                foreach (var line in unmatchedCreditLines)
                {
                    var cacheKey = (
                        statement.BankAccountId,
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
                                    statement.BankAccountId,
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
                        potentialSupplierPaymentLines++;
                    }
                }
            }

            var unmatchedLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Unmatched);

            var reconciledLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Reconciled);

            var ignoredLines = lines.Count(x =>
                x.Status == BankStatementLineStatus.Ignored);

            DateTime? reconciledAtUtc =
                reconciliationDates.TryGetValue(
                    statement.Id,
                    out var reconciledAt)
                    ? reconciledAt
                    : null;

            results.Add(new BankReconciliationReportResponse(
                statement.Id,
                statement.StatementNumber,
                statement.BankAccountId,
                statement.StatementDate,
                statement.PeriodStartDate,
                statement.PeriodEndDate,
                (int)statement.Status,
                statement.CurrencyCode,
                statement.OpeningBalance,
                statement.ClosingBalance,
                calculatedClosingBalance,
                difference,
                lines.Count,
                matchedLines,
                supplierPaymentMatchedLines,
                potentialSupplierPaymentLines,
                unmatchedLines,
                reconciledLines,
                ignoredLines,
                reconciledAtUtc));
        }

        return results;
    }
}
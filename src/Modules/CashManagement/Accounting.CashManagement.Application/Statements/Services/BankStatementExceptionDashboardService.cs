
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class BankStatementExceptionDashboardService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IBankStatementExceptionHistoryRepository _historyRepository;
    private readonly IBankStatementExceptionAgingSettingsRepository _agingSettingsRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankStatementExceptionDashboardService(
        IBankStatementRepository statementRepository,
        IBankStatementExceptionHistoryRepository historyRepository,
        IBankStatementExceptionAgingSettingsRepository agingSettingsRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _statementRepository = statementRepository;
        _historyRepository = historyRepository;
        _agingSettingsRepository = agingSettingsRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankStatementExceptionDashboardResponse>>
        ExecuteAsync(
            Guid accountingBookId,
            Guid? bankAccountId = null,
            DateOnly? periodStartDate = null,
            DateOnly? periodEndDate = null,
            string? status = null,
            CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        if (periodStartDate.HasValue &&
            periodEndDate.HasValue &&
            periodEndDate.Value < periodStartDate.Value)
        {
            throw new ArgumentException(
                "Period end date cannot be earlier than period start date.");
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(status)
            ? null
            : status.Trim();

        var validStatuses = new[] { "Unmatched", "Ignored", "Reinstated" };

        if (normalizedStatus is not null &&
            !validStatuses.Contains(normalizedStatus,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Status must be Unmatched, Ignored, or Reinstated.");
        }

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var agingSettings = await _agingSettingsRepository
            .GetByAccountingBookIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                cancellationToken);

        var warningAfterDays = agingSettings?.WarningAfterDays ?? 3;
        var criticalAfterDays = agingSettings?.CriticalAfterDays ?? 7;
        var overdueAfterDays = agingSettings?.OverdueAfterDays ?? 14;

        var statements = await _statementRepository
            .GetForReconciliationReportAsync(
                tenantId,
                companyId,
                accountingBookId,
                bankAccountId,
                periodStartDate,
                periodEndDate,
                cancellationToken);

        var eligibleLines = statements
            .Where(x => x.Status != BankStatementStatus.Cancelled)
            .SelectMany(statement => statement.Lines
                .Where(line =>
                    line.Status == BankStatementLineStatus.Unmatched ||
                    line.Status == BankStatementLineStatus.Ignored)
                .Select(line => new
                {
                    Statement = statement,
                    Line = line
                }))
            .ToList();

        if (eligibleLines.Count == 0)
            return [];

        var lineIds = eligibleLines
            .Select(x => x.Line.Id)
            .Distinct()
            .ToArray();

        var history = await _historyRepository.GetByStatementLineIdsAsync(
            lineIds,
            tenantId,
            companyId,
            cancellationToken);

        var latestActions = history
            .GroupBy(x => x.BankStatementLineId)
            .ToDictionary(
                group => group.Key,
                group => group.OrderByDescending(x => x.PerformedAtUtc)
                    .First());

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var result = eligibleLines.Select(item =>
        {
            var line = item.Line;

            var displayStatus = line.Status == BankStatementLineStatus.Ignored
                ? "Ignored"
                : latestActions.TryGetValue(line.Id, out var latest) &&
                  string.Equals(latest.Action, "Reinstated",
                      StringComparison.OrdinalIgnoreCase)
                    ? "Reinstated"
                    : "Unmatched";

            var ageInDays = Math.Max(
                0,
                today.DayNumber - line.TransactionDate.DayNumber);

            var agingLevel = ageInDays >= overdueAfterDays
                ? BankStatementExceptionAgingLevel.Overdue
                : ageInDays >= criticalAfterDays
                    ? BankStatementExceptionAgingLevel.Critical
                    : ageInDays >= warningAfterDays
                        ? BankStatementExceptionAgingLevel.Warning
                        : BankStatementExceptionAgingLevel.Normal;

            return new BankStatementExceptionDashboardResponse(
                item.Statement.Id,
                item.Statement.StatementNumber,
                line.Id,
                line.LineNumber,
                line.TransactionDate,
                line.Description,
                line.Reference,
                line.Debit,
                line.Credit,
                line.CurrencyCode,
                displayStatus,
                line.IgnoreReason,
                line.ResolvedByUserId,
                line.ResolvedAtUtc,
                ageInDays,
                agingLevel.ToString());
        });

        if (normalizedStatus is not null)
        {
            result = result.Where(x =>
                string.Equals(
                    x.Status,
                    normalizedStatus,
                    StringComparison.OrdinalIgnoreCase));
        }

        return result
            .OrderByDescending(x => x.AgeInDays)
            .ThenBy(x => x.TransactionDate)
            .ToList();
    }
}

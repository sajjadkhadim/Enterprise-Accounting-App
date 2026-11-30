
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using System.Globalization;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class MonthlyCashFlowReportService
{
    private readonly IJournalEntryRepository _journalRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public MonthlyCashFlowReportService(
        IJournalEntryRepository journalRepository,
        IBankAccountRepository bankAccountRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _journalRepository = journalRepository;
        _bankAccountRepository = bankAccountRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<MonthlyCashFlowReportResponse> ExecuteAsync(
        Guid accountingBookId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        Guid? bankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book ID is required.",
                nameof(accountingBookId));

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException(
                "Bank account ID cannot be empty.",
                nameof(bankAccountId));

        if (periodStartDate > periodEndDate)
            throw new ArgumentException(
                "Period start date cannot be after period end date.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts must be established.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var bankAccounts =
            await _bankAccountRepository.SearchAsync(
                tenantId,
                companyId,
                accountingBookId,
                cancellationToken: cancellationToken);

        if (bankAccountId.HasValue)
        {
            bankAccounts = bankAccounts
                .Where(account => account.Id == bankAccountId.Value)
                .ToList();

            if (bankAccounts.Count == 0)
                throw new KeyNotFoundException(
                    "Bank account was not found in the specified accounting book.");
        }

        var journals =
            await _journalRepository.GetCashFlowJournalsAsync(
                tenantId,
                companyId,
                accountingBookId,
                DateOnly.MinValue,
                periodEndDate,
                cancellationToken);

        var months = new List<MonthlyCashFlowSummary>();

        var currentMonth = new DateOnly(
            periodStartDate.Year,
            periodStartDate.Month,
            1);

        var lastMonth = new DateOnly(
            periodEndDate.Year,
            periodEndDate.Month,
            1);

        while (currentMonth <= lastMonth)
        {
            var monthStart = currentMonth < periodStartDate
                ? periodStartDate
                : currentMonth;

            var monthEnd = currentMonth.AddMonths(1).AddDays(-1);

            if (monthEnd > periodEndDate)
                monthEnd = periodEndDate;

            var openingMovements = journals
                .Where(journal => journal.JournalDate < monthStart)
                .SelectMany(journal => journal.Lines)
                .Where(line =>
                    line.CashFlowActivity != CashFlowActivity.Excluded)
                .ToList();

            var periodMovements = journals
                .Where(journal =>
                    journal.JournalDate >= monthStart &&
                    journal.JournalDate <= monthEnd)
                .SelectMany(journal => journal.Lines)
                .Where(line =>
                    line.CashFlowActivity != CashFlowActivity.Excluded)
                .ToList();

            var currencies = bankAccounts
                .Select(account => account.CurrencyCode)
                .Distinct()
                .OrderBy(currency => currency)
                .ToList();

            var currencySummaries = currencies
                .Select(currency =>
                {
                    var currencyPeriodLines = periodMovements
                        .Where(line =>
                            line.Debit.CurrencyCode == currency)
                        .ToList();

                    var activities = BuildActivitySummaries(
                        currencyPeriodLines
                            .Where(line => bankAccounts.Any(account =>
                                account.GeneralLedgerAccountId == line.AccountId))
                            .ToList());

                    var accountSummaries = bankAccounts
                        .Where(account => account.CurrencyCode == currency)
                        .Select(account =>
                        {
                            var accountOpeningLines = openingMovements
                                .Where(line =>
                                    line.AccountId == account.GeneralLedgerAccountId &&
                                    line.Debit.CurrencyCode == currency)
                                .ToList();

                            var accountPeriodLines = periodMovements
                                .Where(line =>
                                    line.AccountId == account.GeneralLedgerAccountId &&
                                    line.Debit.CurrencyCode == currency)
                                .ToList();

                            var openingBalance = accountOpeningLines.Sum(line =>
                                line.Debit.Amount - line.Credit.Amount);

                            var inflows = accountPeriodLines.Sum(line =>
                                line.Debit.Amount);

                            var outflows = accountPeriodLines.Sum(line =>
                                line.Credit.Amount);

                            var netMovement = inflows - outflows;

                            return new BankAccountCashFlowSummary(
                                account.Id,
                                account.AccountName,
                                account.AccountType.ToString(),
                                openingBalance,
                                inflows,
                                outflows,
                                netMovement,
                                openingBalance + netMovement,
                                BuildActivitySummaries(accountPeriodLines));
                        })
                        .ToList();

                    var opening = accountSummaries.Sum(x => x.OpeningBalance);
                    var inflowTotal = accountSummaries.Sum(x => x.TotalInflows);
                    var outflowTotal = accountSummaries.Sum(x => x.TotalOutflows);
                    var net = inflowTotal - outflowTotal;

                    return new CashFlowCurrencySummary(
                        currency,
                        opening,
                        inflowTotal,
                        outflowTotal,
                        net,
                        opening + net,
                        activities,
                        accountSummaries);
                })
                .ToList();

            months.Add(new MonthlyCashFlowSummary(
                currentMonth.Year,
                currentMonth.Month,
                currentMonth.ToString("MMMM", CultureInfo.InvariantCulture),
                currencySummaries));

            currentMonth = currentMonth.AddMonths(1);
        }

        return new MonthlyCashFlowReportResponse(
            periodStartDate,
            periodEndDate,
            months);
    }

    private static IReadOnlyList<CashFlowActivitySummary>
        BuildActivitySummaries(
            IReadOnlyCollection<Accounting.GeneralLedger.Domain.Journals.Entities.JournalLine> lines)
    {
        return lines
            .GroupBy(line => line.CashFlowActivity)
            .Select(group =>
            {
                var inflows = group.Sum(line => line.Debit.Amount);
                var outflows = group.Sum(line => line.Credit.Amount);

                return new CashFlowActivitySummary(
                    group.Key.ToString(),
                    inflows,
                    outflows,
                    inflows - outflows);
            })
            .OrderBy(activity => activity.Activity)
            .ToList();
    }
}

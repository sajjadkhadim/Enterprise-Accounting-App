
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class CashFlowReportService
{
    private readonly IJournalEntryRepository _journalRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CashFlowReportService(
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

    public async Task<CashFlowReportResponse> ExecuteAsync(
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

        var openingMovements = journals
            .Where(journal => journal.JournalDate < periodStartDate)
            .SelectMany(journal => journal.Lines)
            .Where(line =>
                line.CashFlowActivity != CashFlowActivity.Excluded)
            .ToList();

        var periodMovements = journals
            .Where(journal =>
                journal.JournalDate >= periodStartDate &&
                journal.JournalDate <= periodEndDate)
            .SelectMany(journal => journal.Lines)
            .Where(line =>
                line.CashFlowActivity != CashFlowActivity.Excluded)
            .ToList();

        var currencyCodes = bankAccounts
            .Select(account => account.CurrencyCode)
            .Distinct()
            .OrderBy(currency => currency)
            .ToList();

        var currencySummaries = currencyCodes
            .Select(currency =>
            {
                var currencyPeriodLines = periodMovements
                    .Where(line => line.Debit.CurrencyCode == currency)
                    .ToList();

                var activities = BuildActivitySummaries(
                    currencyPeriodLines.Where(line =>
                        bankAccounts.Any(account =>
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

                        var accountOpeningBalance =
                            accountOpeningLines.Sum(line =>
                                line.Debit.Amount - line.Credit.Amount);

                        var accountInflows = accountPeriodLines.Sum(line =>
                            line.Debit.Amount);

                        var accountOutflows = accountPeriodLines.Sum(line =>
                            line.Credit.Amount);

                        var accountNetMovement =
                            accountInflows - accountOutflows;

                        return new BankAccountCashFlowSummary(
                            account.Id,
                            account.AccountName,
                            account.AccountType.ToString(),
                            accountOpeningBalance,
                            accountInflows,
                            accountOutflows,
                            accountNetMovement,
                            accountOpeningBalance + accountNetMovement,
                            BuildActivitySummaries(accountPeriodLines));
                    })
                    .ToList();

                var openingBalance = accountSummaries.Sum(x =>
                    x.OpeningBalance);

                var totalInflows = accountSummaries.Sum(x =>
                    x.TotalInflows);

                var totalOutflows = accountSummaries.Sum(x =>
                    x.TotalOutflows);

                var netCashMovement = totalInflows - totalOutflows;

                var closingBalance = openingBalance + netCashMovement;

                return new CashFlowCurrencySummary(
                    currency,
                    openingBalance,
                    totalInflows,
                    totalOutflows,
                    netCashMovement,
                    closingBalance,
                    activities,
                    accountSummaries);
            })
            .ToList();

        return new CashFlowReportResponse(
            periodStartDate,
            periodEndDate,
            currencySummaries);
    }

    private static IReadOnlyList<CashFlowActivitySummary>
        BuildActivitySummaries(
            IReadOnlyCollection<Accounting.GeneralLedger.Domain.Journals.Entities.JournalLine> lines)
    {
        return lines
            .GroupBy(line => line.CashFlowActivity)
            .Select(group =>
            {
                var inflows = group.Sum(line =>
                    line.Debit.Amount);

                var outflows = group.Sum(line =>
                    line.Credit.Amount);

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

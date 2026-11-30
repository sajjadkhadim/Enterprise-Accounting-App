
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Enums;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class CashFlowComparisonReportService
{
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CashFlowComparisonReportService(
        IJournalEntryRepository journalEntryRepository,
        IBankAccountRepository bankAccountRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _journalEntryRepository = journalEntryRepository;
        _bankAccountRepository = bankAccountRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<CashFlowComparisonReportResponse> ExecuteAsync(
        Guid accountingBookId,
        DateOnly currentPeriodStartDate,
        DateOnly currentPeriodEndDate,
        DateOnly comparisonPeriodStartDate,
        DateOnly comparisonPeriodEndDate,
        Guid? bankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID cannot be empty.");

        if (currentPeriodStartDate > currentPeriodEndDate)
            throw new ArgumentException("Current period start date cannot be after its end date.");

        if (comparisonPeriodStartDate > comparisonPeriodEndDate)
            throw new ArgumentException("Comparison period start date cannot be after its end date.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new UnauthorizedAccessException("Tenant and company contexts are required.");

        var bankAccounts = await _bankAccountRepository.SearchAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            null,
            cancellationToken);

        if (bankAccountId.HasValue)
            bankAccounts = bankAccounts
                .Where(x => x.Id == bankAccountId.Value)
                .ToList();

        if (bankAccounts.Count == 0)
            throw new KeyNotFoundException("No matching bank accounts were found.");

        var earliestDate = comparisonPeriodStartDate < currentPeriodStartDate
            ? comparisonPeriodStartDate
            : currentPeriodStartDate;

        var latestDate = comparisonPeriodEndDate > currentPeriodEndDate
            ? comparisonPeriodEndDate
            : currentPeriodEndDate;

        var journals = await _journalEntryRepository.GetCashFlowJournalsAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            earliestDate,
            latestDate,
            cancellationToken);

        var currentMovements = journals
            .Where(x => x.JournalDate >= currentPeriodStartDate &&
                        x.JournalDate <= currentPeriodEndDate)
            .SelectMany(x => x.Lines)
            .Where(x => x.CashFlowActivity != CashFlowActivity.Excluded)
            .ToList();

        var comparisonMovements = journals
            .Where(x => x.JournalDate >= comparisonPeriodStartDate &&
                        x.JournalDate <= comparisonPeriodEndDate)
            .SelectMany(x => x.Lines)
            .Where(x => x.CashFlowActivity != CashFlowActivity.Excluded)
            .ToList();

        var currencyCodes = bankAccounts
            .Select(x => x.CurrencyCode)
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        var currencySummaries = new List<CashFlowComparisonCurrencySummary>();

        foreach (var currencyCode in currencyCodes)
        {
            var accountSummaries = new List<BankAccountCashFlowComparisonSummary>();

            foreach (var account in bankAccounts.Where(x => x.CurrencyCode == currencyCode))
            {
                var currentLines = currentMovements
                    .Where(x => x.AccountId == account.GeneralLedgerAccountId &&
                                x.Debit.CurrencyCode == currencyCode)
                    .ToList();

                var comparisonLines = comparisonMovements
                    .Where(x => x.AccountId == account.GeneralLedgerAccountId &&
                                x.Debit.CurrencyCode == currencyCode)
                    .ToList();

                var currentInflows = currentLines.Sum(x => x.Debit.Amount);
                var currentOutflows = currentLines.Sum(x => x.Credit.Amount);

                var comparisonInflows = comparisonLines.Sum(x => x.Debit.Amount);
                var comparisonOutflows = comparisonLines.Sum(x => x.Credit.Amount);

                var currentNet = currentInflows - currentOutflows;
                var comparisonNet = comparisonInflows - comparisonOutflows;

                accountSummaries.Add(new BankAccountCashFlowComparisonSummary(
                    account.Id,
                    account.AccountName,
                    account.AccountType.ToString(),
                    currentInflows,
                    comparisonInflows,
                    currentInflows - comparisonInflows,
                    currentOutflows,
                    comparisonOutflows,
                    currentOutflows - comparisonOutflows,
                    currentNet,
                    comparisonNet,
                    currentNet - comparisonNet));
            }

            var currentTotalInflows = accountSummaries.Sum(x => x.CurrentInflows);
            var comparisonTotalInflows = accountSummaries.Sum(x => x.ComparisonInflows);

            var currentTotalOutflows = accountSummaries.Sum(x => x.CurrentOutflows);
            var comparisonTotalOutflows = accountSummaries.Sum(x => x.ComparisonOutflows);

            var currentTotalNet = currentTotalInflows - currentTotalOutflows;
            var comparisonTotalNet = comparisonTotalInflows - comparisonTotalOutflows;

            currencySummaries.Add(new CashFlowComparisonCurrencySummary(
                currencyCode,
                currentTotalInflows,
                comparisonTotalInflows,
                currentTotalInflows - comparisonTotalInflows,
                currentTotalOutflows,
                comparisonTotalOutflows,
                currentTotalOutflows - comparisonTotalOutflows,
                currentTotalNet,
                comparisonTotalNet,
                currentTotalNet - comparisonTotalNet,
                accountSummaries));
        }

        return new CashFlowComparisonReportResponse(
            currentPeriodStartDate,
            currentPeriodEndDate,
            comparisonPeriodStartDate,
            comparisonPeriodEndDate,
            currencySummaries);
    }
}

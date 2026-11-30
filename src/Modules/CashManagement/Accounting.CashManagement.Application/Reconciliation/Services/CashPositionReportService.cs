
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class CashPositionReportService
{
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CashPositionReportService(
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

    public async Task<CashPositionReportResponse> ExecuteAsync(
        Guid accountingBookId,
        DateOnly asOfDate,
        Guid? bankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID cannot be empty.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new UnauthorizedAccessException(
                "Tenant and company contexts are required.");

        var bankAccounts = await _bankAccountRepository.SearchAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            null,
            cancellationToken);

        if (bankAccountId.HasValue)
        {
            bankAccounts = bankAccounts
                .Where(x => x.Id == bankAccountId.Value)
                .ToList();
        }

        if (bankAccounts.Count == 0)
            throw new KeyNotFoundException(
                "No matching bank accounts were found.");

        var earliestOpeningDate = bankAccounts
            .Where(x => x.OpeningDate.HasValue &&
                        x.OpeningDate.Value <= asOfDate)
            .Select(x => x.OpeningDate!.Value)
            .DefaultIfEmpty(DateOnly.MinValue)
            .Min();

        var journals = await _journalEntryRepository.GetCashFlowJournalsAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            earliestOpeningDate,
            asOfDate,
            cancellationToken);

        var currencySummaries = new List<CashPositionCurrencySummary>();

        foreach (var currencyCode in bankAccounts
                     .Select(x => x.CurrencyCode)
                     .Distinct()
                     .OrderBy(x => x))
        {
            var accountSummaries =
                new List<BankAccountCashPositionSummary>();

            foreach (var account in bankAccounts
                         .Where(x => x.CurrencyCode == currencyCode))
            {
                var accountMovements = journals
                    .Where(j =>
                        j.JournalDate <= asOfDate &&
                        (!account.OpeningDate.HasValue ||
                         j.JournalDate >= account.OpeningDate.Value))
                    .SelectMany(j => j.Lines)
                    .Where(x =>
                        x.AccountId == account.GeneralLedgerAccountId &&
                        x.CashFlowActivity != CashFlowActivity.Excluded &&
                        x.Debit.CurrencyCode == currencyCode)
                    .ToList();

                var totalInflows = accountMovements.Sum(
                    x => x.Debit.Amount);

                var totalOutflows = accountMovements.Sum(
                    x => x.Credit.Amount);

                var openingBalance =
                    account.OpeningDate.HasValue &&
                    account.OpeningDate.Value <= asOfDate
                        ? account.OpeningBalance
                        : 0m;

                var currentBalance =
                    openingBalance + totalInflows - totalOutflows;

                accountSummaries.Add(
                    new BankAccountCashPositionSummary(
                        account.Id,
                        account.AccountName,
                        account.AccountType.ToString(),
                        account.Status.ToString(),
                        openingBalance,
                        totalInflows,
                        totalOutflows,
                        currentBalance));
            }

            currencySummaries.Add(
                new CashPositionCurrencySummary(
                    currencyCode,
                    accountSummaries.Sum(x => x.OpeningBalance),
                    accountSummaries.Sum(x => x.TotalInflows),
                    accountSummaries.Sum(x => x.TotalOutflows),
                    accountSummaries.Sum(x => x.CurrentBalance),
                    accountSummaries));
        }

        return new CashPositionReportResponse(
            asOfDate,
            currencySummaries);
    }
}

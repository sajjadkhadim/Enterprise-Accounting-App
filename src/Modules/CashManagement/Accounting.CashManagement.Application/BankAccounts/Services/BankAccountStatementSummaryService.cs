using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class BankAccountStatementSummaryService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountStatementSummaryService(
        IBankAccountRepository bankAccountRepository,
        IJournalEntryRepository journalEntryRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _bankAccountRepository = bankAccountRepository;
        _journalEntryRepository = journalEntryRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<BankAccountStatementSummaryResponse> ExecuteAsync(
        Guid bankAccountId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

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

        var accountOpeningDate = bankAccount.OpeningDate ?? DateOnly.MinValue;

        var openingBalance = bankAccount.OpeningDate.HasValue &&
                             bankAccount.OpeningDate.Value > fromDate
            ? 0m
            : bankAccount.OpeningBalance;

        var effectiveFromDate = fromDate > accountOpeningDate
            ? accountOpeningDate
            : fromDate;

        var journals = effectiveFromDate > toDate
            ? Array.Empty<Accounting.GeneralLedger.Domain.Journals.Entities.JournalEntry>()
            : await _journalEntryRepository.GetAccountActivityAsync(
                tenantId,
                companyId,
                bankAccount.AccountingBookId,
                bankAccount.GeneralLedgerAccountId,
                effectiveFromDate,
                toDate,
                bankAccount.CurrencyCode,
                cancellationToken);

        var transactions = journals
            .Select(journal =>
            {
                var lines = journal.Lines
                    .Where(line =>
                        line.AccountId == bankAccount.GeneralLedgerAccountId &&
                        line.Debit.CurrencyCode == bankAccount.CurrencyCode)
                    .ToList();

                return new
                {
                    journal.JournalDate,
                    Debit = lines.Sum(line => line.Debit.Amount),
                    Credit = lines.Sum(line => line.Credit.Amount)
                };
            })
            .Where(x => x.Debit != 0 || x.Credit != 0)
            .ToList();

        var priorTransactions = transactions
            .Where(x => x.JournalDate < fromDate)
            .ToList();

        openingBalance += priorTransactions.Sum(x => x.Debit - x.Credit);

        var periodTransactions = transactions
            .Where(x => x.JournalDate >= fromDate &&
                        x.JournalDate <= toDate)
            .ToList();

        var totalDeposits = periodTransactions.Sum(x => x.Debit);
        var totalWithdrawals = periodTransactions.Sum(x => x.Credit);

        var amounts = periodTransactions
            .SelectMany(x => new[] { x.Debit, x.Credit })
            .Where(amount => amount > 0)
            .ToList();

        var depositCount = periodTransactions.Count(x => x.Debit > 0);
        var withdrawalCount = periodTransactions.Count(x => x.Credit > 0);

        var totalTransactions = periodTransactions.Count;

        var closingBalance =
            openingBalance + totalDeposits - totalWithdrawals;

        return new BankAccountStatementSummaryResponse(
            bankAccount.Id,
            bankAccount.AccountName,
            bankAccount.CurrencyCode,
            fromDate,
            toDate,
            openingBalance,
            totalDeposits,
            totalWithdrawals,
            closingBalance,
            totalTransactions,
            depositCount,
            withdrawalCount,
            amounts.Count == 0 ? 0m : amounts.Max(),
            amounts.Count == 0 ? 0m : amounts.Min(),
            amounts.Count == 0 ? 0m : decimal.Round(amounts.Average(), 2));
    }
}
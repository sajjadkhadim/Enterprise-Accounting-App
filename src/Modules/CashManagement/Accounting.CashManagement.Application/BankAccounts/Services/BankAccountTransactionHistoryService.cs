
using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class BankAccountTransactionHistoryService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountTransactionHistoryService(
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

    public async Task<BankAccountTransactionListResponse> ExecuteAsync(
        Guid bankAccountId,
        int pageNumber = 1,
        int pageSize = 20,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        if (fromDate.HasValue &&
            toDate.HasValue &&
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

        var effectiveToDate =
            toDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

        var bankAccount = await _bankAccountRepository.GetByIdAsync(
            bankAccountId,
            tenantId,
            companyId,
            cancellationToken);

        if (bankAccount is null ||
            bankAccount.CompanyId != companyId)
        {
            throw new KeyNotFoundException("Bank account was not found.");
        }

        var activityStartDate =
            bankAccount.OpeningDate ?? DateOnly.MinValue;

        if (activityStartDate > effectiveToDate)
        {
            return new BankAccountTransactionListResponse(
                bankAccount.Id,
                bankAccount.AccountName,
                bankAccount.CurrencyCode,
                pageNumber,
                pageSize,
                0,
                Array.Empty<BankAccountTransactionResponse>());
        }

        var journals = await _journalEntryRepository.GetAccountActivityAsync(
            tenantId,
            companyId,
            bankAccount.AccountingBookId,
            bankAccount.GeneralLedgerAccountId,
            activityStartDate,
            effectiveToDate,
            bankAccount.CurrencyCode,
            cancellationToken);

        var runningBalance = bankAccount.OpeningBalance;

        var allTransactions = new List<BankAccountTransactionResponse>();

        foreach (var journal in journals)
        {
            var accountLines = journal.Lines
                .Where(line =>
                    line.AccountId == bankAccount.GeneralLedgerAccountId &&
                    line.Debit.CurrencyCode == bankAccount.CurrencyCode)
                .ToList();

            if (accountLines.Count == 0)
                continue;

            var debit = accountLines.Sum(line => line.Debit.Amount);
            var credit = accountLines.Sum(line => line.Credit.Amount);

            runningBalance += debit - credit;

            allTransactions.Add(
                new BankAccountTransactionResponse(
                    journal.Id,
                    journal.JournalNumber,
                    journal.JournalDate,
                    journal.Description,
                    debit,
                    credit,
                    runningBalance,
                    bankAccount.CurrencyCode,
                    journal.Status.ToString()));
        }

        var filteredTransactions = allTransactions
            .Where(transaction =>
                !fromDate.HasValue ||
                transaction.JournalDate >= fromDate.Value)
            .ToList();

        var totalCount = filteredTransactions.Count;

        var transactions = filteredTransactions
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new BankAccountTransactionListResponse(
            bankAccount.Id,
            bankAccount.AccountName,
            bankAccount.CurrencyCode,
            pageNumber,
            pageSize,
            totalCount,
            transactions);
    }
}

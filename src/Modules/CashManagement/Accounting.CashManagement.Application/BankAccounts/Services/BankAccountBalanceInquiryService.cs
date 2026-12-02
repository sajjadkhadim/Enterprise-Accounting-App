using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class BankAccountBalanceInquiryService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountBalanceInquiryService(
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

    public async Task<BankAccountBalanceResponse> ExecuteAsync(
        Guid bankAccountId,
        DateOnly? asOfDate = null,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (!_tenantContext.HasTenant)
            throw new InvalidOperationException("Tenant context is required.");

        if (!_companyContext.HasCompany)
            throw new InvalidOperationException("Company context is required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;
        var effectiveDate = asOfDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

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

        var openingDate = bankAccount.OpeningDate;

        if (openingDate.HasValue && openingDate.Value > effectiveDate)
        {
            return new BankAccountBalanceResponse(
                bankAccount.Id,
                bankAccount.AccountName,
                bankAccount.CurrencyCode,
                effectiveDate,
                0m,
                0m,
                0m,
                0m);
        }

        var effectiveOpeningBalance = bankAccount.OpeningBalance;

        var fromDate = openingDate ?? DateOnly.MinValue;

        var journals = await _journalEntryRepository.GetAccountActivityAsync(
            tenantId,
            companyId,
            bankAccount.AccountingBookId,
            bankAccount.GeneralLedgerAccountId,
            fromDate,
            effectiveDate,
            bankAccount.CurrencyCode,
            cancellationToken);

        var deposits = journals
            .SelectMany(journal => journal.Lines)
            .Where(line =>
                line.AccountId == bankAccount.GeneralLedgerAccountId &&
                line.Debit.CurrencyCode == bankAccount.CurrencyCode)
            .Sum(line => line.Debit.Amount);

        var withdrawals = journals
            .SelectMany(journal => journal.Lines)
            .Where(line =>
                line.AccountId == bankAccount.GeneralLedgerAccountId &&
                line.Credit.CurrencyCode == bankAccount.CurrencyCode)
            .Sum(line => line.Credit.Amount);

        var currentBalance =
            effectiveOpeningBalance + deposits - withdrawals;

        return new BankAccountBalanceResponse(
            bankAccount.Id,
            bankAccount.AccountName,
            bankAccount.CurrencyCode,
            effectiveDate,
            effectiveOpeningBalance,
            deposits,
            withdrawals,
            currentBalance);
    }
}
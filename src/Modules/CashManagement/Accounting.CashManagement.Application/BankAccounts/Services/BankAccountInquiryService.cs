using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class BankAccountInquiryService
{
    private readonly IBankAccountRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountInquiryService(
        IBankAccountRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<BankAccountResponse> ExecuteAsync(
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        var bankAccount = await _repository.GetByIdAsync(
            bankAccountId,
            tenantId.Value,
            companyId.Value,
            cancellationToken);

        if (bankAccount is null)
            throw new KeyNotFoundException("Bank account was not found.");

        return new BankAccountResponse(
            bankAccount.Id,
            bankAccount.CompanyId,
            bankAccount.AccountingBookId,
            bankAccount.GeneralLedgerAccountId,
            bankAccount.AccountName,
            bankAccount.BankName,
            bankAccount.BankBranch,
            bankAccount.AccountNumber,
            bankAccount.Iban,
            bankAccount.SwiftCode,
            bankAccount.CurrencyCode,
            bankAccount.AccountType,
            bankAccount.Status,
            bankAccount.OpeningDate,
            bankAccount.OpeningBalance,
            bankAccount.CreatedAtUtc);
    }
}

using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class BankAccountListService
{
    private readonly IBankAccountRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountListService(
        IBankAccountRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankAccountListResponse>> ExecuteAsync(
        Guid accountingBookId,
        string? searchTerm = null,
        CancellationToken cancellationToken = default,
        BankAccountStatus? status = null,
        string? currencyCode = null)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        var accounts = await _repository.SearchAsync(
            tenantId.Value,
            companyId.Value,
            accountingBookId,
            searchTerm,
            cancellationToken,
            status,
            currencyCode);

        return accounts.Select(x => new BankAccountListResponse(
            x.Id,
            x.AccountingBookId,
            x.GeneralLedgerAccountId,
            x.AccountName,
            x.BankName,
            x.AccountNumber,
            x.Iban,
            x.CurrencyCode,
            x.AccountType,
            x.Status,
            x.OpeningBalance)).ToList();
    }
}

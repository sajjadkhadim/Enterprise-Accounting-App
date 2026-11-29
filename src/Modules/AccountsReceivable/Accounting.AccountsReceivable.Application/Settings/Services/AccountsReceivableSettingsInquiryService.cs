
using Accounting.AccountsReceivable.Application.Settings.DTOs;
using Accounting.AccountsReceivable.Domain.Settings.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Settings.Services;

public class AccountsReceivableSettingsInquiryService
{
    private readonly IAccountsReceivableSettingsRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public AccountsReceivableSettingsInquiryService(
        IAccountsReceivableSettingsRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<AccountsReceivableSettingsResponse> GetAsync(
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || companyId is null)
            throw new InvalidOperationException(
                "Tenant and company context are required.");

        var settings = await _repository.GetAsync(
            tenantId!.Value,
            companyId!.Value,
            accountingBookId,
            cancellationToken);

        if (settings is null)
            throw new KeyNotFoundException(
                "Accounts Receivable settings not found.");

        return new AccountsReceivableSettingsResponse
        {
            Id = settings.Id,
            CompanyId = settings.CompanyId,
            AccountingBookId = settings.AccountingBookId,
            ReceivableControlAccountId =
                settings.ReceivableControlAccountId,
            OutputVatAccountId = settings.OutputVatAccountId
        };
    }
}

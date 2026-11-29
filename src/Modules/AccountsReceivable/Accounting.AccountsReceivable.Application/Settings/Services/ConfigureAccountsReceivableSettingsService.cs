
using Accounting.AccountsReceivable.Application.Settings.DTOs;
using Accounting.AccountsReceivable.Domain.Settings.Entities;
using Accounting.AccountsReceivable.Domain.Settings.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Settings.Services;

public class ConfigureAccountsReceivableSettingsService
{
    private readonly IAccountsReceivableSettingsRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public ConfigureAccountsReceivableSettingsService(
        IAccountsReceivableSettingsRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<AccountsReceivableSettingsResponse> ExecuteAsync(
        ConfigureAccountsReceivableSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || companyId is null)
            throw new InvalidOperationException(
                "Tenant and company context are required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var existing = await _repository.GetAsync(
                tenantId!.Value,
                companyId!.Value,
                request.AccountingBookId,
                ct);

            if (existing is not null)
                throw new InvalidOperationException(
                    "Accounts Receivable settings already exist for this accounting book.");

            var accountsValid = await _repository.AccountsAreValidAsync(
                tenantId!.Value,
                request.AccountingBookId,
                request.ReceivableControlAccountId,
                request.OutputVatAccountId,
                ct);

            if (!accountsValid)
                throw new InvalidOperationException(
                    "One or more accounts are invalid, inactive, non-posting, or do not belong to the accounting book.");

            var settings = new AccountsReceivableSettings(
                tenantId!.Value,
                companyId!.Value,
                request.AccountingBookId,
                request.ReceivableControlAccountId,
                request.OutputVatAccountId);

            await _repository.AddAsync(settings, ct);
            await _repository.SaveChangesAsync(ct);

            return new AccountsReceivableSettingsResponse
            {
                Id = settings.Id,
                CompanyId = settings.CompanyId,
                AccountingBookId = settings.AccountingBookId,
                ReceivableControlAccountId =
                    settings.ReceivableControlAccountId,
                OutputVatAccountId = settings.OutputVatAccountId
            };
        }, cancellationToken);
    }
}

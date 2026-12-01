
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class BankStatementExceptionAgingSettingsService
{
    private readonly IBankStatementExceptionAgingSettingsRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public BankStatementExceptionAgingSettingsService(
        IBankStatementExceptionAgingSettingsRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<BankStatementExceptionAgingSettingsResponse> GetAsync(
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        ValidateContext(accountingBookId);

        var settings = await _repository.GetByAccountingBookIdAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            cancellationToken);

        if (settings is null)
        {
            settings = new BankStatementExceptionAgingSettings(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId);

            await _repository.AddAsync(settings, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);
        }

        return Map(settings);
    }

    public async Task<BankStatementExceptionAgingSettingsResponse> UpdateAsync(
        Guid accountingBookId,
        UpdateBankStatementExceptionAgingSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateContext(accountingBookId);

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var settings = await _repository.GetByAccountingBookIdAsync(
                    _tenantContext.TenantId!.Value,
                    _companyContext.CompanyId!.Value,
                    accountingBookId,
                    ct);

                if (settings is null)
                {
                    settings = new BankStatementExceptionAgingSettings(
                        _tenantContext.TenantId!.Value,
                        _companyContext.CompanyId!.Value,
                        accountingBookId,
                        request.WarningAfterDays,
                        request.CriticalAfterDays,
                        request.OverdueAfterDays);

                    await _repository.AddAsync(settings, ct);
                }
                else
                {
                    settings.UpdateThresholds(
                        request.WarningAfterDays,
                        request.CriticalAfterDays,
                        request.OverdueAfterDays);
                }

                await _repository.SaveChangesAsync(ct);

                return Map(settings);
            },
            cancellationToken);
    }

    private void ValidateContext(Guid accountingBookId)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");
    }

    private static BankStatementExceptionAgingSettingsResponse Map(
        BankStatementExceptionAgingSettings settings)
    {
        return new BankStatementExceptionAgingSettingsResponse(
            settings.Id,
            settings.AccountingBookId,
            settings.WarningAfterDays,
            settings.CriticalAfterDays,
            settings.OverdueAfterDays,
            settings.CreatedAtUtc,
            settings.UpdatedAtUtc);
    }
}

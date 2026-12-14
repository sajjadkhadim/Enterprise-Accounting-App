
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class ConfigureFixedAssetImpairmentAccountsService
{
    private readonly IFixedAssetImpairmentAccountsRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ValidateFixedAssetImpairmentAccountsService _validator;

    public ConfigureFixedAssetImpairmentAccountsService(
        IFixedAssetImpairmentAccountsRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork,
        ValidateFixedAssetImpairmentAccountsService validator)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task ExecuteAsync(
        Guid accountingBookId,
        ConfigureFixedAssetImpairmentAccountsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "A tenant and company must be selected.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book is required.",
                nameof(accountingBookId));

        ArgumentNullException.ThrowIfNull(request);

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await _validator.ExecuteAsync(
                accountingBookId,
                request,
                ct);

            var accounts = await _repository.GetAsync(
                tenantId,
                companyId,
                accountingBookId,
                ct);

            if (accounts is null)
            {
                accounts = new FixedAssetImpairmentAccounts(
                    tenantId,
                    companyId,
                    accountingBookId,
                    request.ImpairmentLossAccountId,
                    request.AccumulatedImpairmentAccountId,
                    request.ImpairmentReversalAccountId);

                await _repository.AddAsync(accounts, ct);
            }
            else
            {
                accounts.UpdateAccounts(
                    request.ImpairmentLossAccountId,
                    request.AccumulatedImpairmentAccountId,
                    request.ImpairmentReversalAccountId);
            }

            await _repository.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);
    }
}


using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.GeneralLedger.Domain.Common.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class ValidateFixedAssetImpairmentAccountsService
{
    private readonly IJournalAccountValidator _accountValidator;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ValidateFixedAssetImpairmentAccountsService(
        IJournalAccountValidator accountValidator,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _accountValidator = accountValidator;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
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

        var accountIds = new[]
        {
            request.ImpairmentLossAccountId,
            request.AccumulatedImpairmentAccountId,
            request.ImpairmentReversalAccountId
        };

        if (accountIds.Any(x => x == Guid.Empty))
            throw new ArgumentException(
                "All three impairment accounts are required.");

        if (accountIds.Distinct().Count() != 3)
            throw new ArgumentException(
                "The three impairment accounts must be different.");

        foreach (var accountId in accountIds)
        {
            var isValid = await _accountValidator.IsValidPostingAccountAsync(
                tenantId,
                companyId,
                accountingBookId,
                accountId,
                cancellationToken);

            if (!isValid)
                throw new InvalidOperationException(
                    $"Account {accountId} is not a valid posting account " +
                    "for the selected company and accounting book.");
        }
    }
}

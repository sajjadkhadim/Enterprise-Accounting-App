
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class GetFixedAssetImpairmentHistoryService
{
    private readonly IFixedAssetImpairmentHistoryRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public GetFixedAssetImpairmentHistoryService(
        IFixedAssetImpairmentHistoryRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<FixedAssetImpairmentHistoryResponse>> ExecuteAsync(
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException("A tenant and company must be selected.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.", nameof(accountingBookId));

        if (impairmentId == Guid.Empty)
            throw new ArgumentException("Impairment ID is required.", nameof(impairmentId));

        var history = await _repository.GetByImpairmentIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            impairmentId,
            cancellationToken);

        return history.Select(x => new FixedAssetImpairmentHistoryResponse(
            x.Id,
            x.ImpairmentId,
            (int)x.Status,
            x.Action,
            x.PerformedByUserId,
            x.Notes,
            x.PerformedAtUtc)).ToList();
    }
}

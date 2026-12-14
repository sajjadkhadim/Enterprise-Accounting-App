
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class ListFixedAssetImpairmentsService
{
    private readonly IFixedAssetImpairmentRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ListFixedAssetImpairmentsService(
        IFixedAssetImpairmentRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<FixedAssetImpairmentResponse>> ExecuteAsync(
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        var impairments = await _repository.GetAllAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            cancellationToken);

        return impairments.Select(x => new FixedAssetImpairmentResponse(
            x.Id,
            x.FixedAssetId,
            x.ImpairmentType,
            x.AssessmentDate,
            x.CarryingAmountBefore,
            x.RecoverableAmount,
            x.ImpairmentAmount,
            x.CurrencyCode,
            x.Description,
            x.Status,
            x.JournalEntryId,
            x.RejectionReason,
            x.CreatedAtUtc,
            x.SubmittedAtUtc,
            x.ApprovedAtUtc,
            x.RejectedAtUtc,
            x.PostedAtUtc)).ToList();
    }
}

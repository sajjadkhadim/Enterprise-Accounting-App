
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class GetFixedAssetImpairmentService
{
    private readonly IFixedAssetImpairmentRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public GetFixedAssetImpairmentService(
        IFixedAssetImpairmentRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<FixedAssetImpairmentResponse> ExecuteAsync(
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty || impairmentId == Guid.Empty)
            throw new ArgumentException("Accounting book and impairment IDs are required.");

        var impairment = await _repository.GetByIdAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            impairmentId,
            cancellationToken);

        if (impairment is null)
            throw new InvalidOperationException("The impairment record was not found.");

        return new FixedAssetImpairmentResponse(
            impairment.Id,
            impairment.FixedAssetId,
            impairment.ImpairmentType,
            impairment.AssessmentDate,
            impairment.CarryingAmountBefore,
            impairment.RecoverableAmount,
            impairment.ImpairmentAmount,
            impairment.CurrencyCode,
            impairment.Description,
            impairment.Status,
            impairment.JournalEntryId,
            impairment.RejectionReason,
            impairment.CreatedAtUtc,
            impairment.SubmittedAtUtc,
            impairment.ApprovedAtUtc,
            impairment.RejectedAtUtc,
            impairment.PostedAtUtc);
    }
}

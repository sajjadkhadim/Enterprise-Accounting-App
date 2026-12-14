
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class RejectFixedAssetImpairmentService
{
    private readonly IFixedAssetImpairmentRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly RecordFixedAssetImpairmentHistoryService _historyService;

    public RejectFixedAssetImpairmentService(
        IFixedAssetImpairmentRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork,
        RecordFixedAssetImpairmentHistoryService historyService)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
        _historyService = historyService;
    }

    public async Task<FixedAssetImpairmentResponse> ExecuteAsync(
        Guid accountingBookId,
        Guid impairmentId,
        Guid userId,
        RejectFixedAssetImpairmentRequest request,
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

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.", nameof(userId));

        ArgumentNullException.ThrowIfNull(request);

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var impairment = await _repository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                impairmentId,
                ct);

            if (impairment is null)
                throw new InvalidOperationException("Impairment assessment was not found.");

            impairment.Reject(request.Reason);

            await _repository.SaveChangesAsync(ct);

            await _historyService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                impairment.Id,
                impairment.Status,
                "Rejected",
                userId,
                request.Reason,
                ct);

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
        }, cancellationToken);
    }
}

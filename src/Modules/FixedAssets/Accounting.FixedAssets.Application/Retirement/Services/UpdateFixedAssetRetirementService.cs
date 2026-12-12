
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Retirement.DTOs;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class UpdateFixedAssetRetirementService
{
    private readonly IFixedAssetRetirementRepository _repository;
    private readonly RecordFixedAssetRetirementHistoryService _historyService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFixedAssetRetirementService(
        IFixedAssetRetirementRepository repository,
        RecordFixedAssetRetirementHistoryService historyService,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _historyService = historyService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetRetirementResponse> ExecuteAsync(
        Guid accountingBookId,
        Guid retirementId,
        UpdateFixedAssetRetirementRequest request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "A tenant and company must be selected.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (accountingBookId == Guid.Empty ||
            retirementId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Accounting book, retirement, and user IDs are required.");
        }

        ArgumentNullException.ThrowIfNull(request);

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var retirement = await _repository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                retirementId,
                ct);

            if (retirement is null)
                throw new InvalidOperationException(
                    "The asset retirement record was not found.");

            retirement.UpdateDetails(
                request.Reason,
                request.RetirementDate,
                request.Description,
                request.DecommissioningCost,
                request.EvidenceReference,
                request.EvidenceFileName);

            await _historyService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                retirement.Id,
                retirement.Status,
                "Updated",
                userId,
                "Fixed asset retirement details updated.",
                ct);

            await _repository.SaveChangesAsync(ct);

            return new FixedAssetRetirementResponse(
                retirement.Id,
                retirement.FixedAssetId,
                retirement.Reason,
                retirement.RetirementDate,
                retirement.Description,
                retirement.DecommissioningCost,
                retirement.CurrencyCode,
                retirement.EvidenceReference,
                retirement.EvidenceFileName,
                retirement.Status,
                retirement.RejectionReason,
                retirement.CreatedAtUtc,
                retirement.SubmittedAtUtc,
                retirement.ApprovedAtUtc,
                retirement.RejectedAtUtc,
                retirement.CompletedAtUtc,
                retirement.CompletedByUserId);
        }, cancellationToken);
    }
}

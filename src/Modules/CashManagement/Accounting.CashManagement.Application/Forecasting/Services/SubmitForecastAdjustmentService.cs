
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Forecasting.DTOs;
using Accounting.CashManagement.Domain.Forecasting.Entities;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Forecasting.Services;

public sealed class SubmitForecastAdjustmentService
{
    private readonly IForecastAdjustmentRepository _repository;
    private readonly IForecastAdjustmentAuditLogRepository _auditLogRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitForecastAdjustmentService(
        IForecastAdjustmentRepository repository,
        IForecastAdjustmentAuditLogRepository auditLogRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _auditLogRepository = auditLogRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<ForecastAdjustmentResponse> ExecuteAsync(
        Guid adjustmentId,
        Guid performedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (adjustmentId == Guid.Empty)
            throw new ArgumentException("Adjustment ID is required.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performing user ID is required.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new UnauthorizedAccessException(
                "Tenant and company contexts are required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var adjustment = await _repository.GetForUpdateAsync(
                    adjustmentId,
                    tenantId,
                    companyId,
                    ct);

                if (adjustment is null)
                    throw new KeyNotFoundException(
                        "Forecast adjustment was not found.");

                var previousStatus = (int)adjustment.Status;

                adjustment.SubmitForApproval();

                var auditLog = new ForecastAdjustmentAuditLog(
                    tenantId,
                    companyId,
                    adjustment.AccountingBookId,
                    adjustment.Id,
                    adjustment.Reference,
                    "Submitted",
                    previousStatus,
                    (int)adjustment.Status,
                    performedByUserId);

                await _repository.SaveChangesAsync(ct);
                await _auditLogRepository.AddAsync(auditLog, ct);
                await _auditLogRepository.SaveChangesAsync(ct);

                return Map(adjustment);
            },
            cancellationToken);
    }

    private static ForecastAdjustmentResponse Map(
        ForecastAdjustment adjustment)
    {
        return new ForecastAdjustmentResponse(
            adjustment.Id,
            adjustment.AccountingBookId,
            adjustment.BankAccountId,
            adjustment.Reference,
            adjustment.Description,
            adjustment.AdjustmentType,
            adjustment.Status,
            adjustment.ExpectedDate,
            adjustment.Amount,
            adjustment.CurrencyCode,
            adjustment.CreatedByUserId,
            adjustment.ApprovedByUserId,
            adjustment.CreatedAtUtc,
            adjustment.ApprovedAtUtc);
    }
}

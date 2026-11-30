using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Forecasting.DTOs;
using Accounting.CashManagement.Domain.Forecasting.Entities;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Forecasting.Services;

public sealed class ApproveForecastAdjustmentService
{
    private readonly IForecastAdjustmentRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveForecastAdjustmentService(
        IForecastAdjustmentRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<ForecastAdjustmentResponse> ExecuteAsync(
        Guid adjustmentId,
        Guid approvedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (adjustmentId == Guid.Empty || approvedByUserId == Guid.Empty)
            throw new ArgumentException("Adjustment ID and approver user ID are required.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new UnauthorizedAccessException(
                "Tenant and company contexts are required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var adjustment = await _repository.GetForUpdateAsync(
                    adjustmentId,
                    _tenantContext.TenantId!.Value,
                    _companyContext.CompanyId!.Value,
                    ct);

                if (adjustment is null)
                    throw new KeyNotFoundException(
                        "Forecast adjustment was not found.");

                adjustment.Approve(approvedByUserId);

                await _repository.SaveChangesAsync(ct);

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
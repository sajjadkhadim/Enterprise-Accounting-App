using Accounting.CashManagement.Application.Forecasting.DTOs;
using Accounting.CashManagement.Domain.Forecasting.Entities;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Forecasting.Services;

public sealed class ForecastAdjustmentInquiryService
{
    private readonly IForecastAdjustmentRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ForecastAdjustmentInquiryService(
        IForecastAdjustmentRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<ForecastAdjustmentResponse> ExecuteAsync(
        Guid adjustmentId,
        CancellationToken cancellationToken = default)
    {
        if (adjustmentId == Guid.Empty)
            throw new ArgumentException("Adjustment ID is required.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new UnauthorizedAccessException(
                "Tenant and company contexts are required.");

        var adjustment = await _repository.GetByIdAsync(
            adjustmentId,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        if (adjustment is null)
            throw new KeyNotFoundException(
                "Forecast adjustment was not found.");

        return Map(adjustment);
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
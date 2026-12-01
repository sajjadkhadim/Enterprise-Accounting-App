
using Accounting.CashManagement.Application.Forecasting.DTOs;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Forecasting.Services;

public sealed class ForecastAdjustmentAuditHistoryService
{
    private readonly IForecastAdjustmentAuditLogRepository _auditRepository;
    private readonly IForecastAdjustmentRepository _adjustmentRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ForecastAdjustmentAuditHistoryService(
        IForecastAdjustmentAuditLogRepository auditRepository,
        IForecastAdjustmentRepository adjustmentRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _auditRepository = auditRepository;
        _adjustmentRepository = adjustmentRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<ForecastAdjustmentAuditLogResponse>>
        ExecuteAsync(
            Guid adjustmentId,
            CancellationToken cancellationToken = default)
    {
        if (adjustmentId == Guid.Empty)
            throw new ArgumentException(
                "Forecast adjustment ID is required.",
                nameof(adjustmentId));

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var adjustment = await _adjustmentRepository.GetByIdAsync(
            adjustmentId,
            tenantId,
            companyId,
            cancellationToken);

        if (adjustment is null)
            throw new KeyNotFoundException(
                "Forecast adjustment was not found.");

        var auditLogs = await _auditRepository.GetByAdjustmentIdAsync(
            adjustmentId,
            tenantId,
            companyId,
            cancellationToken);

        return auditLogs
            .Select(x => new ForecastAdjustmentAuditLogResponse(
                x.Id,
                x.ForecastAdjustmentId,
                x.AdjustmentReference,
                x.Action,
                x.PreviousStatus,
                x.NewStatus,
                x.PerformedByUserId,
                x.PerformedAtUtc,
                x.Comments))
            .ToList();
    }
}

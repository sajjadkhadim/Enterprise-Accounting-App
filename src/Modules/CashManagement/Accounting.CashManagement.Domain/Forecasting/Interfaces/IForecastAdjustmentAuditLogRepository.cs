
using Accounting.CashManagement.Domain.Forecasting.Entities;

namespace Accounting.CashManagement.Domain.Forecasting.Interfaces;

public interface IForecastAdjustmentAuditLogRepository
{
    Task AddAsync(
        ForecastAdjustmentAuditLog auditLog,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ForecastAdjustmentAuditLog>> GetByAdjustmentIdAsync(
        Guid adjustmentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

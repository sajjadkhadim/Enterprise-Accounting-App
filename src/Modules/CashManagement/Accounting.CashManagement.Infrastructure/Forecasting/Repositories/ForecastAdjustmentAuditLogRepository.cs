
using Accounting.CashManagement.Domain.Forecasting.Entities;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Forecasting.Repositories;

public sealed class ForecastAdjustmentAuditLogRepository
    : IForecastAdjustmentAuditLogRepository
{
    private readonly AppDbContext _context;

    public ForecastAdjustmentAuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        ForecastAdjustmentAuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<ForecastAdjustmentAuditLog>()
            .AddAsync(auditLog, cancellationToken);
    }

    public async Task<IReadOnlyList<ForecastAdjustmentAuditLog>>
        GetByAdjustmentIdAsync(
            Guid adjustmentId,
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<ForecastAdjustmentAuditLog>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.ForecastAdjustmentId == adjustmentId)
            .OrderByDescending(x => x.PerformedAtUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

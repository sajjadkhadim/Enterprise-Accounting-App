using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public sealed class FixedAssetCipPeriodCloseAuditRepository
    : IFixedAssetCipPeriodCloseAuditRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipPeriodCloseAuditRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        FixedAssetCipPeriodCloseAudit audit,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipPeriodCloseAudit>()
            .AddAsync(audit, cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipPeriodCloseAudit>>
        GetByPeriodCloseAsync(
            Guid tenantId,
            Guid companyId,
            Guid periodCloseId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipPeriodCloseAudit>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.PeriodCloseId == periodCloseId)
            .OrderBy(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
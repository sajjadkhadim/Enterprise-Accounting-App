using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Revaluations.Repositories;

public sealed class AssetRevaluationAuditLogRepository
    : IAssetRevaluationAuditLogRepository
{
    private readonly AppDbContext _context;

    public AssetRevaluationAuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        AssetRevaluationAuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<AssetRevaluationAuditLog>()
            .AddAsync(auditLog, cancellationToken);
    }

    public async Task<(
        IReadOnlyList<AssetRevaluationAuditLog> Items,
        int TotalCount)> GetByRevaluationIdAsync(
            Guid tenantId,
            Guid revaluationId,
            int page,
            int pageSize,
            AssetRevaluationAuditAction? action = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default)
    {
        var query = _context.Set<AssetRevaluationAuditLog>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.RevaluationId == revaluationId);

        if (action.HasValue)
            query = query.Where(x => x.Action == action.Value);

        if (fromDate.HasValue)
            query = query.Where(x => x.PerformedAtUtc >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(x => x.PerformedAtUtc <= toDate.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.PerformedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
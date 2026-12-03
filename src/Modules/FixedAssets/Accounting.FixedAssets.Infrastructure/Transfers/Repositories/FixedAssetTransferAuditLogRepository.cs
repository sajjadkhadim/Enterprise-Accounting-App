
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Repositories;

public sealed class FixedAssetTransferAuditLogRepository
    : IFixedAssetTransferAuditLogRepository
{
    private readonly AppDbContext _context;

    public FixedAssetTransferAuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        FixedAssetTransferAuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetTransferAuditLog>()
            .AddAsync(auditLog, cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetTransferAuditLog>> GetByTransferIdAsync(
        Guid tenantId,
        Guid transferId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetTransferAuditLog>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.TransferId == transferId)
            .OrderBy(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<FixedAssetTransferAuditLog> Items, int TotalCount)>
    GetByTransferIdAsync(
        Guid tenantId,
        Guid transferId,
        int page,
        int pageSize,
        FixedAssetTransferAuditAction? action = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<FixedAssetTransferAuditLog>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.TransferId == transferId);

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

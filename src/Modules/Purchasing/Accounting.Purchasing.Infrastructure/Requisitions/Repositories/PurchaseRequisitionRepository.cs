
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.Requisitions.Entities;
using Accounting.Purchasing.Domain.Requisitions.Enums;
using Accounting.Purchasing.Domain.Requisitions.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Requisitions.Repositories;

public sealed class PurchaseRequisitionRepository
    : IPurchaseRequisitionRepository
{
    private readonly AppDbContext _context;

    public PurchaseRequisitionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PurchaseRequisition?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<PurchaseRequisition>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.Id == requisitionId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<(IReadOnlyList<PurchaseRequisition> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? search,
        PurchaseRequisitionStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var query = _context.Set<PurchaseRequisition>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query = query.Where(x =>
                x.RequisitionNumber.Contains(term) ||
                (x.Description != null && x.Description.Contains(term)));
        }

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.RequisitionDateUtc)
            .ThenByDescending(x => x.RequisitionNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        PurchaseRequisition requisition,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<PurchaseRequisition>()
            .AddAsync(requisition, cancellationToken);
    }

    public async Task<bool> ExistsByNumberAsync(
        string requisitionNumber,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<PurchaseRequisition>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.RequisitionNumber == requisitionNumber,
                cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

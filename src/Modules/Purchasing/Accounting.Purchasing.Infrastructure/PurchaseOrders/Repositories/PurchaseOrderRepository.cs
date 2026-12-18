using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.PurchaseOrders.Entities;
using Accounting.Purchasing.Domain.PurchaseOrders.Enums;
using Accounting.Purchasing.Domain.PurchaseOrders.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.PurchaseOrders.Repositories;

public sealed class PurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly AppDbContext _context;

    public PurchaseOrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PurchaseOrder?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<PurchaseOrder>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.Id == purchaseOrderId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<(IReadOnlyList<PurchaseOrder> Items, int TotalCount)>
        SearchAsync(
            Guid tenantId,
            Guid companyId,
            Guid? supplierId,
            PurchaseOrderStatus? status,
            string? search,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
    {
        var query = _context.Set<PurchaseOrder>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId);

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query = query.Where(x =>
                x.PurchaseOrderNumber.Contains(term) ||
                (x.Notes != null && x.Notes.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string purchaseOrderNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<PurchaseOrder>()
            .AnyAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.PurchaseOrderNumber == purchaseOrderNumber,
                cancellationToken);
    }

    public async Task AddAsync(
        PurchaseOrder purchaseOrder,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<PurchaseOrder>()
            .AddAsync(purchaseOrder, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
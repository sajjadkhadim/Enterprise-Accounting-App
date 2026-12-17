
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.GoodsReceipts.Entities;
using Accounting.Inventory.Domain.GoodsReceipts.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.GoodsReceipts.Repositories;

public sealed class GoodsReceiptRepository : IGoodsReceiptRepository
{
    private readonly AppDbContext _context;

    public GoodsReceiptRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GoodsReceipt?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid receiptId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<GoodsReceipt>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.Id == receiptId,
                cancellationToken);
    }

    public async Task<GoodsReceipt?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string receiptNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<GoodsReceipt>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.ReceiptNumber == receiptNumber,
                cancellationToken);
    }

    public async Task<IReadOnlyList<GoodsReceipt>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<GoodsReceipt>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x => x.TenantId == tenantId
                && x.CompanyId == companyId)
            .OrderByDescending(x => x.ReceiptDateUtc)
            .ThenBy(x => x.ReceiptNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        GoodsReceipt receipt,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<GoodsReceipt>()
            .AddAsync(receipt, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

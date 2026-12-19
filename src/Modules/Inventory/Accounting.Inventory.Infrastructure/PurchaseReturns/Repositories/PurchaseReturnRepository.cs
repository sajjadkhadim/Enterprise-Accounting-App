
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.PurchaseReturns.Entities;
using Accounting.Inventory.Domain.PurchaseReturns.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.PurchaseReturns.Repositories;

public sealed class PurchaseReturnRepository : IPurchaseReturnRepository
{
    private readonly AppDbContext _context;

    public PurchaseReturnRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PurchaseReturn?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseReturnId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<PurchaseReturn>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == purchaseReturnId,
                cancellationToken);
    }

    public async Task<PurchaseReturn?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string returnNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<PurchaseReturn>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.ReturnNumber == returnNumber,
                cancellationToken);
    }
    public async Task<IReadOnlyList<PurchaseReturn>> GetByGoodsReceiptAsync(
        Guid tenantId,
        Guid companyId,
        Guid goodsReceiptId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<PurchaseReturn>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId
                        && x.GoodsReceiptId == goodsReceiptId
                        && x.Status == "Posted")
            .OrderBy(x => x.ReturnDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseReturn>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<PurchaseReturn>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId)
            .OrderByDescending(x => x.ReturnDateUtc)
            .ThenBy(x => x.ReturnNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        PurchaseReturn purchaseReturn,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<PurchaseReturn>()
            .AddAsync(purchaseReturn, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

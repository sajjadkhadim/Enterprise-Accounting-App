
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.StockTransfers.Entities;
using Accounting.Inventory.Domain.StockTransfers.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.StockTransfers.Repositories;

public sealed class InventoryStockTransferRepository
    : IInventoryStockTransferRepository
{
    private readonly AppDbContext _context;

    public InventoryStockTransferRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryStockTransfer?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid transferId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryStockTransfer>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == transferId,
                cancellationToken);
    }

    public async Task<InventoryStockTransfer?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string transferNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryStockTransfer>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.TransferNumber == transferNumber,
                cancellationToken);
    }

    public async Task<IReadOnlyList<InventoryStockTransfer>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<InventoryStockTransfer>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderByDescending(x => x.TransferDateUtc)
            .ThenBy(x => x.TransferNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        InventoryStockTransfer transfer,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<InventoryStockTransfer>()
            .AddAsync(transfer, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

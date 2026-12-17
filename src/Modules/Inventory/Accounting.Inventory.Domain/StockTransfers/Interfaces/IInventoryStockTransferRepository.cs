
using Accounting.Inventory.Domain.StockTransfers.Entities;

namespace Accounting.Inventory.Domain.StockTransfers.Interfaces;

public interface IInventoryStockTransferRepository
{
    Task<InventoryStockTransfer?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid transferId,
        CancellationToken cancellationToken = default);

    Task<InventoryStockTransfer?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string transferNumber,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryStockTransfer>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        InventoryStockTransfer transfer,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

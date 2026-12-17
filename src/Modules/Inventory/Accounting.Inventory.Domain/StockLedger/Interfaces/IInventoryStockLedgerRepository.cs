
using Accounting.Inventory.Domain.StockLedger.Entities;

namespace Accounting.Inventory.Domain.StockLedger.Interfaces;

public interface IInventoryStockLedgerRepository
{
    Task<InventoryStockLedgerEntry?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid entryId,
        CancellationToken ct = default);

    Task<IReadOnlyList<InventoryStockLedgerEntry>> GetByItemAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid? warehouseId = null,
        Guid? warehouseLocationId = null,
        CancellationToken ct = default);

    Task<IReadOnlyList<InventoryStockLedgerEntry>> GetBySourceAsync(
        Guid tenantId,
        Guid companyId,
        string sourceType,
        Guid sourceId,
        CancellationToken ct = default);

    Task<decimal> GetOnHandQuantityAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        Guid? warehouseLocationId = null,
        CancellationToken ct = default);

    Task<IReadOnlyList<InventoryStockLedgerEntry>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid? warehouseId = null,
        CancellationToken ct = default);
 
    Task AddAsync(
        InventoryStockLedgerEntry entry,
        CancellationToken ct = default);

    Task AddRangeAsync(
        IEnumerable<InventoryStockLedgerEntry> entries,
        CancellationToken ct = default);

    Task SaveChangesAsync(
        CancellationToken ct = default);
}

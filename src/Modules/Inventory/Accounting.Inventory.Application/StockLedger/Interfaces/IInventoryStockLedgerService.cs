
using Accounting.Inventory.Application.StockLedger.DTOs;

namespace Accounting.Inventory.Application.StockLedger.Interfaces;

public interface IInventoryStockLedgerService
{
    Task<IReadOnlyList<InventoryStockLedgerEntryResponse>> GetItemHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid? warehouseId = null,
        Guid? warehouseLocationId = null,
        CancellationToken ct = default);

    Task<IReadOnlyList<InventoryStockBalanceResponse>> GetStockBalancesAsync(
        Guid tenantId,
        Guid companyId,
        Guid? warehouseId = null,
        CancellationToken ct = default);

    Task<decimal> GetOnHandQuantityAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        Guid? warehouseLocationId = null,
        CancellationToken ct = default);
}


using Accounting.Inventory.Application.StockLedger.DTOs;
using Accounting.Inventory.Application.StockLedger.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Interfaces;

namespace Accounting.Inventory.Application.StockLedger.Services;

public class InventoryStockLedgerService : IInventoryStockLedgerService
{
    private readonly IInventoryStockLedgerRepository _repository;

    public InventoryStockLedgerService(
        IInventoryStockLedgerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<InventoryStockLedgerEntryResponse>>
        GetItemHistoryAsync(
            Guid tenantId,
            Guid companyId,
            Guid inventoryItemId,
            Guid? warehouseId = null,
            Guid? warehouseLocationId = null,
            CancellationToken ct = default)
    {
        var entries = await _repository.GetByItemAsync(
            tenantId,
            companyId,
            inventoryItemId,
            warehouseId,
            warehouseLocationId,
            ct);

        return entries.Select(x => new InventoryStockLedgerEntryResponse
        {
            Id = x.Id,
            CompanyId = x.CompanyId,
            InventoryItemId = x.InventoryItemId,
            WarehouseId = x.WarehouseId,
            WarehouseLocationId = x.WarehouseLocationId,
            TransactionType = x.TransactionType,
            SourceType = x.SourceType,
            SourceId = x.SourceId,
            SourceReference = x.SourceReference,
            TransactionDateUtc = x.TransactionDateUtc,
            QuantityChange = x.QuantityChange,
            UnitCost = x.UnitCost,
            ValueChange = x.ValueChange,
            CurrencyCode = x.CurrencyCode
        }).ToList();
    }

    public async Task<IReadOnlyList<InventoryStockBalanceResponse>>
        GetStockBalancesAsync(
            Guid tenantId,
            Guid companyId,
            Guid? warehouseId = null,
            CancellationToken ct = default)
    {
        var entries = await _repository.GetAllAsync(
            tenantId,
            companyId,
            warehouseId,
            ct);

        return entries
            .GroupBy(x => new
            {
                x.InventoryItemId,
                x.WarehouseId,
                x.WarehouseLocationId,
                x.CurrencyCode
            })
            .Select(group => new InventoryStockBalanceResponse
            {
                InventoryItemId = group.Key.InventoryItemId,
                WarehouseId = group.Key.WarehouseId,
                WarehouseLocationId = group.Key.WarehouseLocationId,
                OnHandQuantity = group.Sum(x => x.QuantityChange),
                CurrencyCode = group.Key.CurrencyCode,
                InventoryValue = 0m
            })
            .OrderBy(x => x.InventoryItemId)
            .ThenBy(x => x.WarehouseId)
            .ThenBy(x => x.WarehouseLocationId)
            .ToList();
    }

    public Task<decimal> GetOnHandQuantityAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        Guid? warehouseLocationId = null,
        CancellationToken ct = default)
    {
        return _repository.GetOnHandQuantityAsync(
            tenantId,
            companyId,
            inventoryItemId,
            warehouseId,
            warehouseLocationId,
            ct);
    }
}

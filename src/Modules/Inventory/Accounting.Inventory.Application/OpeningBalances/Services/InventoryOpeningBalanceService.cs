
using Accounting.Application.Abstractions;
using Accounting.Inventory.Application.OpeningBalances.DTOs;
using Accounting.Inventory.Application.OpeningBalances.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.OpeningBalances.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;
using InventoryOpeningBalanceEntity =
    Accounting.Inventory.Domain.OpeningBalances.Entities.InventoryOpeningBalance;

namespace Accounting.Inventory.Application.OpeningBalances.Services;

public sealed class InventoryOpeningBalanceService
    : IInventoryOpeningBalanceService
{
    private readonly IInventoryOpeningBalanceRepository _openingBalanceRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IWarehouseLocationRepository _locationRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InventoryOpeningBalanceService(
        IInventoryOpeningBalanceRepository openingBalanceRepository,
        IInventoryItemRepository itemRepository,
        IWarehouseRepository warehouseRepository,
        IWarehouseLocationRepository locationRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IUnitOfWork unitOfWork
        )
    {
        _openingBalanceRepository = openingBalanceRepository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _locationRepository = locationRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<InventoryOpeningBalanceResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        string referenceNumber,
        DateTime openingDateUtc,
        decimal openingQuantity,
        decimal unitCost,
        string currencyCode = "AED",
        Guid? warehouseLocationId = null,
        CancellationToken cancellationToken = default)
    {
        var item = await _itemRepository.GetByIdAsync(
            tenantId, companyId, inventoryItemId, cancellationToken);

        if (item is null)
            throw new KeyNotFoundException("Inventory item was not found.");

        if (!item.IsActive)
            throw new InvalidOperationException("Inventory item is inactive.");

        var warehouse = await _warehouseRepository.GetByIdAsync(
            tenantId, companyId, warehouseId, cancellationToken);

        if (warehouse is null)
            throw new KeyNotFoundException("Warehouse was not found.");

        if (!warehouse.IsActive)
            throw new InvalidOperationException("Warehouse is inactive.");

        if (warehouseLocationId.HasValue)
        {
            var location = await _locationRepository.GetByIdAsync(
                tenantId,
                companyId,
                warehouseId,
                warehouseLocationId.Value,
                cancellationToken);

            if (location is null)
                throw new KeyNotFoundException(
                    "Warehouse location was not found.");

            if (!location.IsActive)
                throw new InvalidOperationException(
                    "Warehouse location is inactive.");
        }

        var existing = await _openingBalanceRepository.GetByReferenceAsync(
            tenantId, companyId, referenceNumber, cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                "An opening balance with this reference number already exists.");

        var openingBalance = new InventoryOpeningBalanceEntity(
            tenantId,
            companyId,
            inventoryItemId,
            warehouseId,
            referenceNumber,
            openingDateUtc,
            openingQuantity,
            unitCost,
            currencyCode,
            warehouseLocationId);

        await _openingBalanceRepository.AddAsync(
            openingBalance, cancellationToken);

        await _openingBalanceRepository.SaveChangesAsync(cancellationToken);

        return Map(openingBalance);
    }

    public async Task<InventoryOpeningBalanceResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid openingBalanceId,
        CancellationToken cancellationToken = default)
    {
        var openingBalance = await GetOpeningBalanceAsync(
            tenantId, companyId, openingBalanceId, cancellationToken);

        return Map(openingBalance);
    }

    public async Task<IReadOnlyList<InventoryOpeningBalanceResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var balances = await _openingBalanceRepository.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return balances.Select(Map).ToList();
    }

    public async Task PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid openingBalanceId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var openingBalance = await GetOpeningBalanceAsync(
                    tenantId,
                    companyId,
                    openingBalanceId,
                    ct);

                var existingEntries = await _stockLedgerRepository.GetBySourceAsync(
                    tenantId,
                    companyId,
                    "OpeningBalance",
                    openingBalance.Id,
                    ct);

                if (existingEntries.Count > 0)
                    throw new InvalidOperationException(
                        "Stock ledger entries already exist for this opening balance.");

                openingBalance.Post(userId);

                var ledgerEntry = new InventoryStockLedgerEntry(
                    tenantId,
                    companyId,
                    openingBalance.InventoryItemId,
                    openingBalance.WarehouseId,
                    "OpeningBalance",
                    "OpeningBalance",
                    openingBalance.Id,
                    openingBalance.ReferenceNumber,
                    openingBalance.OpeningDateUtc,
                    openingBalance.OpeningQuantity,
                    openingBalance.UnitCost,
                    openingBalance.CurrencyCode,
                    openingBalance.WarehouseLocationId);

                await _stockLedgerRepository.AddAsync(ledgerEntry, ct);

                await _openingBalanceRepository.SaveChangesAsync(ct);
                await _stockLedgerRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }

    private async Task<InventoryOpeningBalanceEntity> GetOpeningBalanceAsync(
        Guid tenantId,
        Guid companyId,
        Guid openingBalanceId,
        CancellationToken cancellationToken)
    {
        var openingBalance = await _openingBalanceRepository.GetByIdAsync(
            tenantId, companyId, openingBalanceId, cancellationToken);

        return openingBalance ?? throw new KeyNotFoundException(
            "Inventory opening balance was not found.");
    }

    private static InventoryOpeningBalanceResponse Map(
        InventoryOpeningBalanceEntity balance)
    {
        return new InventoryOpeningBalanceResponse
        {
            Id = balance.Id,
            CompanyId = balance.CompanyId,
            InventoryItemId = balance.InventoryItemId,
            WarehouseId = balance.WarehouseId,
            WarehouseLocationId = balance.WarehouseLocationId,
            ReferenceNumber = balance.ReferenceNumber,
            OpeningDateUtc = balance.OpeningDateUtc,
            OpeningQuantity = balance.OpeningQuantity,
            UnitCost = balance.UnitCost,
            TotalValue = balance.TotalValue,
            CurrencyCode = balance.CurrencyCode,
            Status = balance.Status,
            PostedAtUtc = balance.PostedAtUtc,
            PostedByUserId = balance.PostedByUserId
        };
    }
}

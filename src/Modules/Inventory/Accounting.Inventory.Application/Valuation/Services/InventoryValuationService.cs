
using Accounting.Inventory.Application.Valuation.DTOs;
using Accounting.Inventory.Application.Valuation.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.Valuation.Entities;
using Accounting.Inventory.Domain.Valuation.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;

namespace Accounting.Inventory.Application.Valuation.Services;

public sealed class InventoryValuationService : IInventoryValuationService
{
    private readonly IInventoryValuationRepository _valuationRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IWarehouseLocationRepository _locationRepository;

    public InventoryValuationService(
        IInventoryValuationRepository valuationRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IInventoryItemRepository itemRepository,
        IWarehouseRepository warehouseRepository,
        IWarehouseLocationRepository locationRepository)
    {
        _valuationRepository = valuationRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _locationRepository = locationRepository;
    }

    public async Task<InventoryValuationResponse> CalculateAsync(
        Guid tenantId,
        Guid companyId,
        CalculateInventoryValuationRequest request,
        CancellationToken cancellationToken = default)
    {
        var method = request.CostingMethod.Trim();
        var currency = request.CurrencyCode.Trim().ToUpperInvariant();

        if (method is not "FIFO" and not "WeightedAverage" and not "StandardCost")
            throw new InvalidOperationException(
                "Unsupported inventory costing method.");

        if (string.IsNullOrWhiteSpace(request.CurrencyCode))
            throw new InvalidOperationException(
                "Currency code is required.");

        if (method == "StandardCost" &&
            (!request.StandardUnitCost.HasValue ||
             request.StandardUnitCost.Value < 0))
        {
            throw new InvalidOperationException(
                "A valid standard unit cost is required for Standard Costing.");
        }

        var item = await _itemRepository.GetByIdAsync(
            tenantId,
            companyId,
            request.InventoryItemId,
            cancellationToken);

        if (item is null || !item.IsActive)
            throw new InvalidOperationException(
                "The inventory item does not exist or is inactive.");

        var warehouse = await _warehouseRepository.GetByIdAsync(
            tenantId,
            companyId,
            request.WarehouseId,
            cancellationToken);

        if (warehouse is null || !warehouse.IsActive)
            throw new InvalidOperationException(
                "The warehouse does not exist or is inactive.");

        if (request.WarehouseLocationId.HasValue)
        {
            var location = await _locationRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.WarehouseId,
                request.WarehouseLocationId.Value,
                cancellationToken);

            if (location is null || !location.IsActive)
                throw new InvalidOperationException(
                    "The warehouse location does not exist or is inactive.");
        }

        var entries = await _stockLedgerRepository.GetByItemAsync(
            tenantId,
            companyId,
            request.InventoryItemId,
            request.WarehouseId,
            request.WarehouseLocationId,
            cancellationToken);

        var movements = entries
            .Where(x => x.CurrencyCode == currency)
            .OrderBy(x => x.TransactionDateUtc)
            .ThenBy(x => x.Id)
            .ToList();

        var quantityOnHand = movements.Sum(x => x.QuantityChange);

        if (quantityOnHand < 0)
            throw new InvalidOperationException(
                "Cannot value inventory with a negative stock balance.");

        decimal unitCost;
        decimal totalValue;

        switch (method)
        {
            case "FIFO":
                (quantityOnHand, unitCost, totalValue) =
                    CalculateFifo(movements);
                break;

            case "WeightedAverage":
                (quantityOnHand, unitCost, totalValue) =
                    CalculateWeightedAverage(movements);
                break;

            case "StandardCost":
                unitCost = request.StandardUnitCost!.Value;
                totalValue = quantityOnHand * unitCost;
                break;

            default:
                throw new InvalidOperationException(
                    "Unsupported inventory costing method.");
        }

        var valuation = await _valuationRepository.GetByItemAsync(
            tenantId,
            companyId,
            request.InventoryItemId,
            request.WarehouseId,
            request.WarehouseLocationId,
            method,
            currency,
            cancellationToken);

        if (valuation is null)
        {
            valuation = new InventoryValuation(
                tenantId,
                companyId,
                request.InventoryItemId,
                request.WarehouseId,
                quantityOnHand,
                unitCost,
                method,
                DateTime.UtcNow,
                currency,
                request.WarehouseLocationId);

            await _valuationRepository.AddAsync(
                valuation,
                cancellationToken);
        }
        else
        {
            valuation.UpdateValuation(
                quantityOnHand,
                unitCost,
                DateTime.UtcNow);
        }

        await _valuationRepository.SaveChangesAsync(
            cancellationToken);

        return Map(valuation);
    }

    public async Task<InventoryValuationResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid valuationId,
        CancellationToken cancellationToken = default)
    {
        var valuation = await _valuationRepository.GetByIdAsync(
            tenantId,
            companyId,
            valuationId,
            cancellationToken);

        return valuation is null ? null : Map(valuation);
    }

    public async Task<IReadOnlyList<InventoryValuationResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid? warehouseId = null,
        CancellationToken cancellationToken = default)
    {
        var valuations = await _valuationRepository.GetAllAsync(
            tenantId,
            companyId,
            warehouseId,
            cancellationToken);

        return valuations.Select(Map).ToList();
    }

    private static (
        decimal Quantity,
        decimal UnitCost,
        decimal TotalValue) CalculateFifo(
        IReadOnlyList<Domain.StockLedger.Entities.InventoryStockLedgerEntry> movements)
    {
        var layers = new Queue<FifoLayer>();

        foreach (var movement in movements)
        {
            if (movement.QuantityChange > 0)
            {
                layers.Enqueue(new FifoLayer(
                    movement.QuantityChange,
                    movement.UnitCost));
            }
            else if (movement.QuantityChange < 0)
            {
                var remainingToConsume = Math.Abs(
                    movement.QuantityChange);

                while (remainingToConsume > 0)
                {
                    if (layers.Count == 0)
                        throw new InvalidOperationException(
                            "FIFO costing found insufficient historical stock layers.");

                    var layer = layers.Peek();
                    var consumed = Math.Min(
                        remainingToConsume,
                        layer.RemainingQuantity);

                    layer.RemainingQuantity -= consumed;
                    remainingToConsume -= consumed;

                    if (layer.RemainingQuantity == 0)
                        layers.Dequeue();
                }
            }
        }

        var quantity = layers.Sum(x => x.RemainingQuantity);
        var totalValue = layers.Sum(
            x => x.RemainingQuantity * x.UnitCost);

        var unitCost = quantity == 0
            ? 0m
            : totalValue / quantity;

        return (quantity, unitCost, totalValue);
    }

    private static (
        decimal Quantity,
        decimal UnitCost,
        decimal TotalValue) CalculateWeightedAverage(
        IReadOnlyList<Domain.StockLedger.Entities.InventoryStockLedgerEntry> movements)
    {
        decimal quantity = 0m;
        decimal totalValue = 0m;

        foreach (var movement in movements)
        {
            if (movement.QuantityChange > 0)
            {
                quantity += movement.QuantityChange;
                totalValue += movement.QuantityChange * movement.UnitCost;
            }
            else if (movement.QuantityChange < 0)
            {
                var quantityToConsume = Math.Abs(
                    movement.QuantityChange);

                if (quantityToConsume > quantity)
                    throw new InvalidOperationException(
                        "Weighted Average costing found insufficient historical stock.");

                var averageCost = quantity == 0
                    ? 0m
                    : totalValue / quantity;

                totalValue -= quantityToConsume * averageCost;
                quantity -= quantityToConsume;
            }
        }

        if (quantity == 0)
            totalValue = 0m;

        var unitCost = quantity == 0
            ? 0m
            : totalValue / quantity;

        return (quantity, unitCost, totalValue);
    }

    private static InventoryValuationResponse Map(
        InventoryValuation valuation)
    {
        return new InventoryValuationResponse
        {
            Id = valuation.Id,
            CompanyId = valuation.CompanyId,
            InventoryItemId = valuation.InventoryItemId,
            WarehouseId = valuation.WarehouseId,
            WarehouseLocationId = valuation.WarehouseLocationId,
            CostingMethod = valuation.CostingMethod,
            CurrencyCode = valuation.CurrencyCode,
            QuantityOnHand = valuation.QuantityOnHand,
            UnitCost = valuation.UnitCost,
            TotalValue = valuation.TotalValue,
            ValuationDateUtc = valuation.ValuationDateUtc
        };
    }

    private sealed class FifoLayer(
        decimal quantity,
        decimal unitCost)
    {
        public decimal RemainingQuantity { get; set; } = quantity;
        public decimal UnitCost { get; } = unitCost;
    }
}

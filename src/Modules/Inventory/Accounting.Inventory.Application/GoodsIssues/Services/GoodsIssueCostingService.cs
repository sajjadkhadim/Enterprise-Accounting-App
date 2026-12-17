
using Accounting.Inventory.Application.GoodsIssues.DTOs;
using Accounting.Inventory.Application.GoodsIssues.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.Valuation.Interfaces;

namespace Accounting.Inventory.Application.GoodsIssues.Services;

public sealed class GoodsIssueCostingService : IGoodsIssueCostingService
{
    private readonly IInventoryCostingPolicyRepository _policyRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;

    public GoodsIssueCostingService(
        IInventoryCostingPolicyRepository policyRepository,
        IInventoryItemRepository itemRepository,
        IInventoryStockLedgerRepository stockLedgerRepository)
    {
        _policyRepository = policyRepository;
        _itemRepository = itemRepository;
        _stockLedgerRepository = stockLedgerRepository;
    }

    public async Task<GoodsIssueCostResult> CalculateCostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid inventoryItemId,
        Guid warehouseId,
        Guid? warehouseLocationId,
        DateTime transactionDateUtc,
        decimal issuedQuantity,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty ||
            accountingBookId == Guid.Empty || inventoryItemId == Guid.Empty ||
            warehouseId == Guid.Empty)
            throw new ArgumentException("Required costing identifiers are missing.");

        if (issuedQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(issuedQuantity));

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        var currency = currencyCode.Trim().ToUpperInvariant();

        var policy = await _policyRepository.GetByAccountingBookAsync(
            tenantId, companyId, accountingBookId, cancellationToken);

        if (policy is null || !policy.IsActive)
            throw new InvalidOperationException(
                "An active inventory costing policy is required.");

        var movements = await _stockLedgerRepository.GetByItemAsync(
            tenantId,
            companyId,
            inventoryItemId,
            warehouseId,
            warehouseLocationId,
            cancellationToken);

        var relevantMovements = movements
            .Where(x => x.CurrencyCode == currency &&
                        x.TransactionDateUtc <= transactionDateUtc)
            .OrderBy(x => x.TransactionDateUtc)
            .ThenBy(x => x.Id)
            .ToList();

        if (relevantMovements.Count == 0)
            throw new InvalidOperationException(
                "No stock ledger movements exist for this item and location.");

        // Reject historical posting when later movements already exist.
        if (movements.Any(x => x.CurrencyCode == currency &&
                               x.TransactionDateUtc > transactionDateUtc))
            throw new InvalidOperationException(
                "Backdated goods issues are not supported when later stock movements exist.");

        decimal unitCost;

        switch (policy.CostingMethod)
        {
            case "StandardCost":
            {
                var item = await _itemRepository.GetByIdAsync(
                    tenantId, companyId, inventoryItemId, cancellationToken);

                if (item is null || !item.IsActive)
                    throw new InvalidOperationException(
                        "The inventory item was not found or is inactive.");

                if (item.StandardUnitCost <= 0)
                    throw new InvalidOperationException(
                        "A positive standard unit cost must be configured for this item.");

                unitCost = item.StandardUnitCost;
                break;
            }

            case "WeightedAverage":
                unitCost = CalculateWeightedAverageCost(
                    relevantMovements, issuedQuantity);
                break;

            case "FIFO":
                unitCost = CalculateFifoCost(
                    relevantMovements, issuedQuantity);
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported costing method: {policy.CostingMethod}.");
        }

        unitCost = decimal.Round(unitCost, 4, MidpointRounding.AwayFromZero);

        return new GoodsIssueCostResult
        {
            InventoryItemId = inventoryItemId,
            IssuedQuantity = issuedQuantity,
            UnitCost = unitCost,
            TotalCost = decimal.Round(
                unitCost * issuedQuantity, 2, MidpointRounding.AwayFromZero),
            CurrencyCode = currency
        };
    }

    private static decimal CalculateWeightedAverageCost(
        IReadOnlyList<InventoryStockLedgerEntry> movements,
        decimal issuedQuantity)
    {
        decimal quantityOnHand = 0;
        decimal inventoryValue = 0;

        foreach (var movement in movements)
        {
            if (movement.QuantityChange > 0)
            {
                quantityOnHand += movement.QuantityChange;
                inventoryValue += movement.QuantityChange * movement.UnitCost;
            }
            else
            {
                var outgoingQuantity = Math.Abs(movement.QuantityChange);

                if (outgoingQuantity > quantityOnHand)
                    throw new InvalidOperationException(
                        "Historical stock movements contain insufficient stock.");

                var averageCost = quantityOnHand == 0
                    ? 0
                    : inventoryValue / quantityOnHand;

                quantityOnHand -= outgoingQuantity;
                inventoryValue -= outgoingQuantity * averageCost;
            }
        }

        if (quantityOnHand < issuedQuantity)
            throw new InvalidOperationException(
                "Insufficient stock for the requested goods issue.");

        if (quantityOnHand <= 0)
            throw new InvalidOperationException("No stock is available to cost.");

        return inventoryValue / quantityOnHand;
    }

    private static decimal CalculateFifoCost(
        IReadOnlyList<InventoryStockLedgerEntry> movements,
        decimal issuedQuantity)
    {
        var layers = new Queue<(decimal Quantity, decimal UnitCost)>();

        foreach (var movement in movements)
        {
            if (movement.QuantityChange > 0)
            {
                layers.Enqueue((movement.QuantityChange, movement.UnitCost));
                continue;
            }

            var remaining = Math.Abs(movement.QuantityChange);

            while (remaining > 0)
            {
                if (layers.Count == 0)
                    throw new InvalidOperationException(
                        "Historical stock movements contain insufficient FIFO layers.");

                var layer = layers.Dequeue();
                var consumed = Math.Min(remaining, layer.Quantity);

                remaining -= consumed;
                var layerRemaining = layer.Quantity - consumed;

                if (layerRemaining > 0)
                    layers.EnqueueFront(layerRemaining, layer.UnitCost);
            }
        }

        var required = issuedQuantity;
        decimal totalCost = 0;

        while (required > 0)
        {
            if (layers.Count == 0)
                throw new InvalidOperationException(
                    "Insufficient FIFO stock for the requested goods issue.");

            var layer = layers.Dequeue();
            var consumed = Math.Min(required, layer.Quantity);

            totalCost += consumed * layer.UnitCost;
            required -= consumed;

            var layerRemaining = layer.Quantity - consumed;

            if (layerRemaining > 0)
                layers.EnqueueFront(layerRemaining, layer.UnitCost);
        }

        return totalCost / issuedQuantity;
    }
}

internal static class GoodsIssueCostingQueueExtensions
{
    public static void EnqueueFront<T>(this Queue<T> queue, T item)
    {
        var items = queue.ToArray();
        queue.Clear();
        queue.Enqueue(item);

        foreach (var existing in items)
            queue.Enqueue(existing);
    }

    public static void EnqueueFront(
        this Queue<(decimal Quantity, decimal UnitCost)> queue,
        decimal quantity,
        decimal unitCost)
    {
        queue.EnqueueFront((quantity, unitCost));
    }
}

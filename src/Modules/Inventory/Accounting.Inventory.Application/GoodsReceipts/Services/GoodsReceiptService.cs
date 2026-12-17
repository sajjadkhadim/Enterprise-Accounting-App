
using Accounting.Application.Abstractions;
using Accounting.Inventory.Application.GoodsReceipts.DTOs;
using Accounting.Inventory.Application.GoodsReceipts.Interfaces;
using Accounting.Inventory.Domain.GoodsReceipts.Entities;
using Accounting.Inventory.Domain.GoodsReceipts.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;

namespace Accounting.Inventory.Application.GoodsReceipts.Services;

public sealed class GoodsReceiptService : IGoodsReceiptService
{
    private readonly IGoodsReceiptRepository _receiptRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IWarehouseLocationRepository _locationRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GoodsReceiptService(
        IGoodsReceiptRepository receiptRepository,
        IInventoryItemRepository itemRepository,
        IWarehouseRepository warehouseRepository,
        IWarehouseLocationRepository locationRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IUnitOfWork unitOfWork)
    {
        _receiptRepository = receiptRepository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _locationRepository = locationRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<GoodsReceiptResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateGoodsReceiptRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "A goods receipt must contain at least one line.");

        var existing = await _receiptRepository.GetByNumberAsync(
            tenantId,
            companyId,
            request.ReceiptNumber,
            cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                "A goods receipt with this receipt number already exists.");

        var warehouse = await _warehouseRepository.GetByIdAsync(
            tenantId,
            companyId,
            request.WarehouseId,
            cancellationToken);

        if (warehouse is null)
            throw new KeyNotFoundException("Warehouse was not found.");

        if (!warehouse.IsActive)
            throw new InvalidOperationException("Warehouse is inactive.");

        var receipt = new GoodsReceipt(
            tenantId,
            companyId,
            request.ReceiptNumber,
            request.WarehouseId,
            request.ReceiptDateUtc,
            request.CurrencyCode,
            request.SupplierName,
            request.SupplierReference);

        foreach (var lineRequest in request.Lines)
        {
            var item = await _itemRepository.GetByIdAsync(
                tenantId,
                companyId,
                lineRequest.InventoryItemId,
                cancellationToken);

            if (item is null)
                throw new KeyNotFoundException(
                    $"Inventory item '{lineRequest.InventoryItemId}' was not found.");

            if (!item.IsActive)
                throw new InvalidOperationException(
                    $"Inventory item '{item.ItemCode}' is inactive.");

            if (lineRequest.WarehouseLocationId.HasValue)
            {
                var location = await _locationRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.WarehouseId,
                    lineRequest.WarehouseLocationId.Value,
                    cancellationToken);

                if (location is null)
                    throw new KeyNotFoundException(
                        "Warehouse location was not found.");

                if (!location.IsActive)
                    throw new InvalidOperationException(
                        "Warehouse location is inactive.");
            }

            var line = new GoodsReceiptLine(
                tenantId,
                companyId,
                receipt.Id,
                lineRequest.InventoryItemId,
                request.WarehouseId,
                lineRequest.ReceivedQuantity,
                lineRequest.UnitCost,
                lineRequest.WarehouseLocationId);

            receipt.AddLine(line);
        }

        await _receiptRepository.AddAsync(receipt, cancellationToken);
        await _receiptRepository.SaveChangesAsync(cancellationToken);

        return Map(receipt);
    }

    public async Task<GoodsReceiptResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid receiptId,
        CancellationToken cancellationToken = default)
    {
        var receipt = await GetReceiptAsync(
            tenantId, companyId, receiptId, cancellationToken);

        return Map(receipt);
    }

    public async Task<IReadOnlyList<GoodsReceiptResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var receipts = await _receiptRepository.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return receipts.Select(Map).ToList();
    }

    public async Task PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid receiptId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var receipt = await GetReceiptAsync(
                    tenantId, companyId, receiptId, ct);

                var existingEntries = await _stockLedgerRepository.GetBySourceAsync(
                    tenantId,
                    companyId,
                    "GoodsReceipt",
                    receipt.Id,
                    ct);

                if (existingEntries.Count > 0)
                    throw new InvalidOperationException(
                        "Stock ledger entries already exist for this goods receipt.");

                receipt.Post(userId);

                foreach (var line in receipt.Lines)
                {
                    var ledgerEntry = new InventoryStockLedgerEntry(
                        tenantId,
                        companyId,
                        line.InventoryItemId,
                        line.WarehouseId,
                        "GoodsReceipt",
                        "GoodsReceipt",
                        receipt.Id,
                        $"{receipt.ReceiptNumber}:{line.Id.ToString("D")}",
                        receipt.ReceiptDateUtc,
                        line.ReceivedQuantity,
                        line.UnitCost,
                        receipt.CurrencyCode,
                        line.WarehouseLocationId);

                    await _stockLedgerRepository.AddAsync(ledgerEntry, ct);
                }

                await _receiptRepository.SaveChangesAsync(ct);
                await _stockLedgerRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }

    private async Task<GoodsReceipt> GetReceiptAsync(
        Guid tenantId,
        Guid companyId,
        Guid receiptId,
        CancellationToken cancellationToken)
    {
        var receipt = await _receiptRepository.GetByIdAsync(
            tenantId, companyId, receiptId, cancellationToken);

        return receipt ?? throw new KeyNotFoundException(
            "Goods receipt was not found.");
    }

    private static GoodsReceiptResponse Map(GoodsReceipt receipt)
    {
        var lines = receipt.Lines.Select(line =>
            new GoodsReceiptLineResponse
            {
                Id = line.Id,
                InventoryItemId = line.InventoryItemId,
                WarehouseId = line.WarehouseId,
                WarehouseLocationId = line.WarehouseLocationId,
                ReceivedQuantity = line.ReceivedQuantity,
                UnitCost = line.UnitCost,
                LineTotal = line.LineTotal
            }).ToList();

        return new GoodsReceiptResponse
        {
            Id = receipt.Id,
            CompanyId = receipt.CompanyId,
            ReceiptNumber = receipt.ReceiptNumber,
            SupplierName = receipt.SupplierName,
            SupplierReference = receipt.SupplierReference,
            WarehouseId = receipt.WarehouseId,
            ReceiptDateUtc = receipt.ReceiptDateUtc,
            CurrencyCode = receipt.CurrencyCode,
            Status = receipt.Status,
            PostedAtUtc = receipt.PostedAtUtc,
            PostedByUserId = receipt.PostedByUserId,
            TotalValue = lines.Sum(x => x.LineTotal),
            Lines = lines
        };
    }
}

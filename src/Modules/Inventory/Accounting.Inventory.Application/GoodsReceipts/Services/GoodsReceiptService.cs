
using Accounting.AccountsPayable.Domain.Suppliers.Enums;
using Accounting.AccountsPayable.Domain.Suppliers.Repositories;
using Accounting.Application.Abstractions;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.Inventory.Application.Accounting.Interfaces;
using Accounting.Inventory.Application.GoodsReceipts.DTOs;
using Accounting.Inventory.Application.GoodsReceipts.Interfaces;
using Accounting.Inventory.Domain.GoodsReceipts.Entities;
using Accounting.Inventory.Domain.GoodsReceipts.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;
using Accounting.Purchasing.Domain.PurchaseOrders.Entities;
using Accounting.Purchasing.Domain.PurchaseOrders.Enums;
using Accounting.Purchasing.Domain.PurchaseOrders.Interfaces;

namespace Accounting.Inventory.Application.GoodsReceipts.Services;

public sealed class GoodsReceiptService : IGoodsReceiptService
{
    private readonly IGoodsReceiptRepository _receiptRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IWarehouseLocationRepository _locationRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IInventoryGlAccountMappingService _glMappingService;
    private readonly IInventoryJournalService _inventoryJournalService;


    private readonly IUnitOfWork _unitOfWork;

    public GoodsReceiptService(
        IGoodsReceiptRepository receiptRepository,
        IInventoryItemRepository itemRepository,
        IWarehouseRepository warehouseRepository,
        IWarehouseLocationRepository locationRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IPurchaseOrderRepository purchaseOrderRepository,
        ISupplierRepository supplierRepository,
        IInventoryGlAccountMappingService glMappingService,
        IInventoryJournalService inventoryJournalService,
        IUnitOfWork unitOfWork)
    {
        _receiptRepository = receiptRepository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _locationRepository = locationRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _supplierRepository = supplierRepository;
        _glMappingService = glMappingService;
        _inventoryJournalService = inventoryJournalService;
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

        if (request.SupplierId == Guid.Empty)
            throw new InvalidOperationException("Supplier is required.");

        var supplier = await _supplierRepository.GetByIdAsync(
            request.SupplierId,
            tenantId,
            companyId,
            cancellationToken);

        if (supplier is null)
            throw new InvalidOperationException("Supplier was not found.");

        if (supplier.Status != SupplierStatus.Active)
            throw new InvalidOperationException("Only active suppliers can be used for goods receipts.");

        if (!string.Equals(
                supplier.CurrencyCode,
                request.CurrencyCode,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Goods receipt currency must match the supplier currency.");
        }

        // Validate the optional Purchase Order.
        PurchaseOrder? purchaseOrder = null;

        if (request.PurchaseOrderId.HasValue)
        {
            purchaseOrder = await _purchaseOrderRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.PurchaseOrderId.Value,
                cancellationToken);

            if (purchaseOrder is null)
                throw new KeyNotFoundException("Purchase order was not found.");

            if (purchaseOrder.SupplierId != supplier.Id)
                throw new InvalidOperationException(
                    "Goods receipt supplier must match the purchase order supplier.");

            if (purchaseOrder.Status is not (
                PurchaseOrderStatus.SentToSupplier or
                PurchaseOrderStatus.PartiallyReceived))
            {
                throw new InvalidOperationException(
                    "Goods can only be received against purchase orders sent to suppliers or partially received.");
            }

            if (!string.Equals(
                purchaseOrder.CurrencyCode,
                request.CurrencyCode,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Goods receipt currency must match the purchase order currency.");
            }

            if (request.Lines.Any(x => !x.PurchaseOrderLineId.HasValue))
                throw new InvalidOperationException(
                    "Every line in a purchase order receipt must reference a purchase order line.");

            if (request.Lines.Select(x => x.PurchaseOrderLineId).Distinct().Count()
                != request.Lines.Count)
            {
                throw new InvalidOperationException(
                    "A purchase order line cannot appear more than once in a goods receipt.");
            }

            foreach (var lineRequest in request.Lines)
            {
                var purchaseOrderLine = purchaseOrder.Lines.SingleOrDefault(
                    x => x.Id == lineRequest.PurchaseOrderLineId!.Value);

                if (purchaseOrderLine is null)
                    throw new InvalidOperationException(
                        "A referenced purchase order line does not belong to this purchase order.");

                if (purchaseOrderLine.InventoryItemId != lineRequest.InventoryItemId)
                    throw new InvalidOperationException(
                        "The inventory item does not match the purchase order line.");

                if (lineRequest.ReceivedQuantity <= 0)
                    throw new InvalidOperationException(
                        "Received quantity must be positive.");

                if (purchaseOrderLine.ReceivedQuantity + lineRequest.ReceivedQuantity
                    > purchaseOrderLine.OrderedQuantity)
                {
                    throw new InvalidOperationException(
                        $"Received quantity exceeds the remaining quantity for purchase order line {purchaseOrderLine.LineNumber}.");
                }
            }
        }
        else if (request.Lines.Any(x => x.PurchaseOrderLineId.HasValue))
        {
            throw new InvalidOperationException(
                "A purchase order line reference requires a purchase order header reference.");
        }

        var receipt = new GoodsReceipt(
            tenantId,
            companyId,
            supplier.Id,
            request.ReceiptNumber,
            request.WarehouseId,
            request.ReceiptDateUtc,
            request.CurrencyCode,
            request.SupplierName,
            request.SupplierReference);

        if (purchaseOrder is not null)
            receipt.LinkPurchaseOrder(purchaseOrder.Id);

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
                lineRequest.WarehouseLocationId,
                lineRequest.PurchaseOrderLineId);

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
        Guid accountingBookId,
        Guid receiptId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var receipt = await GetReceiptAsync(
                    tenantId, companyId, receiptId, ct);

                if (accountingBookId == Guid.Empty)
                    throw new ArgumentException("Accounting book ID is required.");

                var mapping = await _glMappingService.GetAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    ct);

                if (mapping is null || !mapping.IsActive)
                    throw new InvalidOperationException(
                        "An active inventory GL account mapping is required for this accounting book.");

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

                // Update received quantities on the linked Purchase Order.
                if (receipt.PurchaseOrderId.HasValue)
                {
                    var linkedLines = receipt.Lines
                        .Where(x => x.PurchaseOrderLineId.HasValue)
                        .ToList();

                    if (linkedLines.Count != receipt.Lines.Count)
                        throw new InvalidOperationException(
                            "Every goods receipt line must reference a purchase order line.");

                    var receivedQuantities = linkedLines
                        .GroupBy(x => x.PurchaseOrderLineId!.Value)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Sum(x => x.ReceivedQuantity));

                    var purchaseOrder = await _purchaseOrderRepository.GetByIdAsync(
                        tenantId,
                        companyId,
                        receipt.PurchaseOrderId.Value,
                        ct);

                    if (purchaseOrder is null)
                        throw new KeyNotFoundException(
                            "Linked purchase order was not found.");

                    purchaseOrder.RecordGoodsReceipt(receivedQuantities);

                    await _purchaseOrderRepository.SaveChangesAsync(ct);
                }
                else if (receipt.Lines.Any(x => x.PurchaseOrderLineId.HasValue))
                {
                    throw new InvalidOperationException(
                        "Purchase order line references require a linked purchase order.");
                }

                var totalReceiptValue = receipt.Lines.Sum(line => line.LineTotal);

                if (totalReceiptValue <= 0)
                    throw new InvalidOperationException(
                        "Goods receipt value must be greater than zero to create an accounting journal.");

                var journalId = await _inventoryJournalService.CreateDraftAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    userId,
                    DateOnly.FromDateTime(receipt.ReceiptDateUtc),
                    $"Goods Receipt {receipt.ReceiptNumber}",
                    JournalType.Purchase,
                    new[]
                    {
                    new InventoryJournalLineRequest(
                        mapping.InventoryAssetAccountId,
                        "Inventory received",
                        totalReceiptValue,
                        0m,
                        receipt.CurrencyCode),

                    new InventoryJournalLineRequest(
                        mapping.GoodsReceivedNotInvoicedAccountId,
                        "Goods received not invoiced",
                        0m,
                        totalReceiptValue,
                        receipt.CurrencyCode)
                    },
                    ct);

                receipt.LinkJournalEntry(journalId);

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
                PurchaseOrderLineId = line.PurchaseOrderLineId,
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
            SupplierId = receipt.SupplierId,
            SupplierName = receipt.SupplierName,
            SupplierReference = receipt.SupplierReference,
            WarehouseId = receipt.WarehouseId,
            ReceiptDateUtc = receipt.ReceiptDateUtc,
            CurrencyCode = receipt.CurrencyCode,
            Status = receipt.Status,
            PostedAtUtc = receipt.PostedAtUtc,
            PostedByUserId = receipt.PostedByUserId,
            JournalEntryId = receipt.JournalEntryId,
            PurchaseOrderId = receipt.PurchaseOrderId,
            TotalValue = lines.Sum(x => x.LineTotal),
            Lines = lines
        };
    }
}


using Accounting.Application.Abstractions;
using Accounting.Inventory.Application.StockTransfers.DTOs;
using Accounting.Inventory.Application.StockTransfers.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.StockTransfers.Entities;
using Accounting.Inventory.Domain.StockTransfers.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;

namespace Accounting.Inventory.Application.StockTransfers.Services;

public sealed class InventoryStockTransferService
    : IInventoryStockTransferService
{
    private readonly IInventoryStockTransferRepository _transferRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IWarehouseLocationRepository _locationRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InventoryStockTransferService(
        IInventoryStockTransferRepository transferRepository,
        IInventoryItemRepository itemRepository,
        IWarehouseRepository warehouseRepository,
        IWarehouseLocationRepository locationRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _locationRepository = locationRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<InventoryStockTransferResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateInventoryStockTransferRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Lines.Count == 0)
            throw new InvalidOperationException(
                "A stock transfer must contain at least one line.");

        var existing = await _transferRepository.GetByNumberAsync(
            tenantId, companyId, request.TransferNumber, cancellationToken);

        if (existing != null)
            throw new InvalidOperationException(
                "A transfer with this number already exists.");

        var sourceWarehouse = await _warehouseRepository.GetByIdAsync(
            tenantId, companyId, request.SourceWarehouseId, cancellationToken);

        if (sourceWarehouse == null || !sourceWarehouse.IsActive)
            throw new InvalidOperationException(
                "The source warehouse does not exist or is inactive.");

        var destinationWarehouse = await _warehouseRepository.GetByIdAsync(
            tenantId, companyId, request.DestinationWarehouseId, cancellationToken);

        if (destinationWarehouse == null || !destinationWarehouse.IsActive)
            throw new InvalidOperationException(
                "The destination warehouse does not exist or is inactive.");

        var transfer = new InventoryStockTransfer(
            tenantId,
            companyId,
            request.TransferNumber,
            request.SourceWarehouseId,
            request.DestinationWarehouseId,
            request.TransferDateUtc,
            request.CurrencyCode);

        foreach (var lineRequest in request.Lines)
        {
            var item = await _itemRepository.GetByIdAsync(
                tenantId, companyId, lineRequest.InventoryItemId, cancellationToken);

            if (item == null || !item.IsActive)
                throw new InvalidOperationException(
                    $"Inventory item {lineRequest.InventoryItemId} does not exist or is inactive.");

            if (lineRequest.SourceWarehouseLocationId.HasValue)
            {
                var sourceLocation = await _locationRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.SourceWarehouseId,
                    lineRequest.SourceWarehouseLocationId.Value,
                    cancellationToken);

                if (sourceLocation == null || !sourceLocation.IsActive)
                    throw new InvalidOperationException(
                        "The source warehouse location does not exist or is inactive.");
            }

            if (lineRequest.DestinationWarehouseLocationId.HasValue)
            {
                var destinationLocation = await _locationRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.DestinationWarehouseId,
                    lineRequest.DestinationWarehouseLocationId.Value,
                    cancellationToken);

                if (destinationLocation == null || !destinationLocation.IsActive)
                    throw new InvalidOperationException(
                        "The destination warehouse location does not exist or is inactive.");
            }

            var line = new InventoryStockTransferLine(
                tenantId,
                companyId,
                transfer.Id,
                lineRequest.InventoryItemId,
                request.SourceWarehouseId,
                request.DestinationWarehouseId,
                lineRequest.TransferQuantity,
                lineRequest.UnitCost,
                lineRequest.SourceWarehouseLocationId,
                lineRequest.DestinationWarehouseLocationId);

            transfer.AddLine(line);
        }

        await _transferRepository.AddAsync(transfer, cancellationToken);
        await _transferRepository.SaveChangesAsync(cancellationToken);

        return Map(transfer);
    }

    public async Task<InventoryStockTransferResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid transferId,
        CancellationToken cancellationToken = default)
    {
        var transfer = await _transferRepository.GetByIdAsync(
            tenantId, companyId, transferId, cancellationToken);

        return transfer == null ? null : Map(transfer);
    }

    public async Task<IReadOnlyList<InventoryStockTransferResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var transfers = await _transferRepository.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return transfers.Select(Map).ToList();
    }

    public async Task<InventoryStockTransferResponse> PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid transferId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var transfer = await _transferRepository.GetByIdAsync(
                    tenantId, companyId, transferId, ct);

                if (transfer == null)
                    throw new InvalidOperationException(
                        "Stock transfer was not found.");

                var existingEntries =
                    await _stockLedgerRepository.GetBySourceAsync(
                        tenantId, companyId, "StockTransfer", transfer.Id, ct);

                if (existingEntries.Count > 0)
                    throw new InvalidOperationException(
                        "Stock ledger entries already exist for this transfer.");

                var requiredQuantities = new Dictionary<
                    (Guid ItemId, Guid WarehouseId, Guid? LocationId), decimal>();

                foreach (var line in transfer.Lines)
                {
                    var key = (
                        line.InventoryItemId,
                        line.SourceWarehouseId,
                        line.SourceWarehouseLocationId);

                    requiredQuantities[key] =
                        requiredQuantities.GetValueOrDefault(key)
                        + line.TransferQuantity;
                }

                foreach (var requirement in requiredQuantities)
                {
                    var available = await _stockLedgerRepository
                        .GetOnHandQuantityAsync(
                            tenantId,
                            companyId,
                            requirement.Key.ItemId,
                            requirement.Key.WarehouseId,
                            requirement.Key.LocationId,
                            ct);

                    if (available < requirement.Value)
                        throw new InvalidOperationException(
                            $"Insufficient stock for item {requirement.Key.ItemId}. " +
                            $"Available: {available}, required: {requirement.Value}.");
                }

                transfer.Post(userId);

                var entries = new List<InventoryStockLedgerEntry>();

                foreach (var line in transfer.Lines)
                {
                    var lineReference = line.Id.ToString("D");

                    entries.Add(new InventoryStockLedgerEntry(
                        tenantId,
                        companyId,
                        line.InventoryItemId,
                        line.SourceWarehouseId,
                        "StockTransferOut",
                        "StockTransfer",
                        transfer.Id,
                        $"{lineReference}:OUT",
                        transfer.TransferDateUtc,
                        -line.TransferQuantity,
                        line.UnitCost,
                        transfer.CurrencyCode,
                        line.SourceWarehouseLocationId));

                    entries.Add(new InventoryStockLedgerEntry(
                        tenantId,
                        companyId,
                        line.InventoryItemId,
                        line.DestinationWarehouseId,
                        "StockTransferIn",
                        "StockTransfer",
                        transfer.Id,
                        $"{lineReference}:IN",
                        transfer.TransferDateUtc,
                        line.TransferQuantity,
                        line.UnitCost,
                        transfer.CurrencyCode,
                        line.DestinationWarehouseLocationId));
                }

                await _stockLedgerRepository.AddRangeAsync(entries, ct);
                await _transferRepository.SaveChangesAsync(ct);
                await _stockLedgerRepository.SaveChangesAsync(ct);

                return Map(transfer);
            },
            cancellationToken);
    }

    private static InventoryStockTransferResponse Map(
        InventoryStockTransfer transfer)
    {
        return new InventoryStockTransferResponse
        {
            Id = transfer.Id,
            CompanyId = transfer.CompanyId,
            TransferNumber = transfer.TransferNumber,
            SourceWarehouseId = transfer.SourceWarehouseId,
            DestinationWarehouseId = transfer.DestinationWarehouseId,
            TransferDateUtc = transfer.TransferDateUtc,
            CurrencyCode = transfer.CurrencyCode,
            Status = transfer.Status,
            PostedAtUtc = transfer.PostedAtUtc,
            PostedByUserId = transfer.PostedByUserId,
            TotalValue = transfer.Lines.Sum(x => x.LineTotal),
            Lines = transfer.Lines.Select(x =>
                new InventoryStockTransferLineResponse
                {
                    Id = x.Id,
                    InventoryItemId = x.InventoryItemId,
                    SourceWarehouseId = x.SourceWarehouseId,
                    DestinationWarehouseId = x.DestinationWarehouseId,
                    SourceWarehouseLocationId = x.SourceWarehouseLocationId,
                    DestinationWarehouseLocationId = x.DestinationWarehouseLocationId,
                    TransferQuantity = x.TransferQuantity,
                    UnitCost = x.UnitCost,
                    LineTotal = x.LineTotal
                }).ToList()
        };
    }
}

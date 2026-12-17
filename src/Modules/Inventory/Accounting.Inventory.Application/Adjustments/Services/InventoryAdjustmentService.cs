
using Accounting.Application.Abstractions;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.Inventory.Application.Accounting.Interfaces;
using Accounting.Inventory.Application.Adjustments.DTOs;
using Accounting.Inventory.Application.Adjustments.Interfaces;
using Accounting.Inventory.Domain.Adjustments.Entities;
using Accounting.Inventory.Domain.Adjustments.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;

namespace Accounting.Inventory.Application.Adjustments.Services;

public sealed class InventoryAdjustmentService : IInventoryAdjustmentService
{
    private readonly IInventoryAdjustmentRepository _adjustmentRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IWarehouseLocationRepository _locationRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IInventoryGlAccountMappingService _glMappingService;
    private readonly IInventoryJournalService _inventoryJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public InventoryAdjustmentService(
        IInventoryAdjustmentRepository adjustmentRepository,
        IInventoryItemRepository itemRepository,
        IWarehouseRepository warehouseRepository,
        IWarehouseLocationRepository locationRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IInventoryGlAccountMappingService glMappingService,
        IInventoryJournalService inventoryJournalService,
        IUnitOfWork unitOfWork)
    {
        _adjustmentRepository = adjustmentRepository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _locationRepository = locationRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _glMappingService = glMappingService;
        _inventoryJournalService = inventoryJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<InventoryAdjustmentResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateInventoryAdjustmentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Lines.Count == 0)
            throw new InvalidOperationException(
                "At least one adjustment line is required.");

        var existing = await _adjustmentRepository.GetByNumberAsync(
            tenantId,
            companyId,
            request.AdjustmentNumber,
            cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                "An adjustment with this number already exists.");

        var warehouse = await _warehouseRepository.GetByIdAsync(
            tenantId,
            companyId,
            request.WarehouseId,
            cancellationToken);

        if (warehouse is null || !warehouse.IsActive)
            throw new InvalidOperationException(
                "The warehouse does not exist or is inactive.");

        var adjustment = new InventoryAdjustment(
            tenantId,
            companyId,
            request.AdjustmentNumber,
            request.WarehouseId,
            request.AdjustmentDateUtc,
            request.AdjustmentType,
            request.Reason,
            request.CurrencyCode);

        foreach (var lineRequest in request.Lines)
        {
            var item = await _itemRepository.GetByIdAsync(
                tenantId,
                companyId,
                lineRequest.InventoryItemId,
                cancellationToken);

            if (item is null || !item.IsActive)
                throw new InvalidOperationException(
                    $"Inventory item {lineRequest.InventoryItemId} does not exist or is inactive.");

            if (lineRequest.WarehouseLocationId.HasValue)
            {
                var location = await _locationRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.WarehouseId,
                    lineRequest.WarehouseLocationId.Value,
                    cancellationToken);

                if (location is null || !location.IsActive)
                    throw new InvalidOperationException(
                        "The warehouse location does not exist or is inactive.");
            }

            if (request.AdjustmentType == "Decrease" &&
                !lineRequest.WarehouseLocationId.HasValue)
            {
                throw new InvalidOperationException(
                    "A warehouse location is required for decrease adjustments.");
            }

            var line = new InventoryAdjustmentLine(
                tenantId,
                companyId,
                adjustment.Id,
                lineRequest.InventoryItemId,
                request.WarehouseId,
                lineRequest.Quantity,
                lineRequest.UnitCost,
                lineRequest.WarehouseLocationId);

            adjustment.AddLine(line);
        }

        await _adjustmentRepository.AddAsync(
            adjustment,
            cancellationToken);

        await _adjustmentRepository.SaveChangesAsync(
            cancellationToken);

        return Map(adjustment);
    }

    public async Task<InventoryAdjustmentResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid adjustmentId,
        CancellationToken cancellationToken = default)
    {
        var adjustment = await _adjustmentRepository.GetByIdAsync(
            tenantId,
            companyId,
            adjustmentId,
            cancellationToken);

        return adjustment is null ? null : Map(adjustment);
    }

    public async Task<IReadOnlyList<InventoryAdjustmentResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var adjustments = await _adjustmentRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        return adjustments.Select(Map).ToList();
    }

    public async Task<InventoryAdjustmentResponse> PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid adjustmentId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                if (accountingBookId == Guid.Empty)
                    throw new ArgumentException(
                        "Accounting book ID is required.");

                var adjustment = await _adjustmentRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    adjustmentId,
                    ct);

                if (adjustment is null)
                    throw new InvalidOperationException(
                        "Inventory adjustment was not found.");

                var mapping = await _glMappingService.GetAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    ct);

                if (mapping is null || !mapping.IsActive)
                    throw new InvalidOperationException(
                        "An active inventory GL account mapping is required.");

                var existingEntries =
                    await _stockLedgerRepository.GetBySourceAsync(
                        tenantId,
                        companyId,
                        "InventoryAdjustment",
                        adjustment.Id,
                        ct);

                if (existingEntries.Count > 0)
                    throw new InvalidOperationException(
                        "Stock ledger entries already exist for this adjustment.");

                var ledgerEntries = new List<InventoryStockLedgerEntry>();

                foreach (var line in adjustment.Lines)
                {
                    var quantityChange =
                        adjustment.AdjustmentType == "Increase"
                            ? line.Quantity
                            : -line.Quantity;

                    if (quantityChange < 0)
                    {
                        var availableQuantity =
                            await _stockLedgerRepository.GetOnHandQuantityAsync(
                                tenantId,
                                companyId,
                                line.InventoryItemId,
                                line.WarehouseId,
                                line.WarehouseLocationId,
                                ct);

                        if (availableQuantity < line.Quantity)
                            throw new InvalidOperationException(
                                $"Insufficient stock for item {line.InventoryItemId}. " +
                                $"Available: {availableQuantity}, required: {line.Quantity}.");
                    }

                    ledgerEntries.Add(new InventoryStockLedgerEntry(
                        tenantId,
                        companyId,
                        line.InventoryItemId,
                        line.WarehouseId,
                        "InventoryAdjustment",
                        "InventoryAdjustment",
                        adjustment.Id,
                        line.Id.ToString("D"),
                        adjustment.AdjustmentDateUtc,
                        quantityChange,
                        line.UnitCost,
                        adjustment.CurrencyCode,
                        line.WarehouseLocationId));
                }

                var totalAdjustmentValue = adjustment.Lines.Sum(
                    line => line.LineTotal);

                if (totalAdjustmentValue <= 0)
                    throw new InvalidOperationException(
                        "Inventory adjustment value must be greater than zero to create an accounting journal.");

                adjustment.Post(userId);

                IReadOnlyCollection<InventoryJournalLineRequest> journalLines;

                if (adjustment.AdjustmentType == "Increase")
                {
                    journalLines = new[]
                    {
                    new InventoryJournalLineRequest(
                        mapping.InventoryAssetAccountId,
                        "Inventory adjustment increase",
                        totalAdjustmentValue,
                        0m,
                        adjustment.CurrencyCode),

                    new InventoryJournalLineRequest(
                        mapping.InventoryAdjustmentGainAccountId,
                        "Inventory adjustment gain",
                        0m,
                        totalAdjustmentValue,
                        adjustment.CurrencyCode)
                    };
                }
                else
                {
                    journalLines = new[]
                    {
                    new InventoryJournalLineRequest(
                        mapping.InventoryAdjustmentLossAccountId,
                        "Inventory adjustment loss",
                        totalAdjustmentValue,
                        0m,
                        adjustment.CurrencyCode),

                    new InventoryJournalLineRequest(
                        mapping.InventoryAssetAccountId,
                        "Inventory adjustment decrease",
                        0m,
                        totalAdjustmentValue,
                        adjustment.CurrencyCode)
                    };
                }

                var journalId = await _inventoryJournalService.CreateDraftAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    userId,
                    DateOnly.FromDateTime(adjustment.AdjustmentDateUtc),
                    $"Inventory Adjustment {adjustment.AdjustmentNumber}",
                    JournalType.Adjustment,
                    journalLines,
                    ct);

                adjustment.LinkJournalEntry(journalId);

                await _stockLedgerRepository.AddRangeAsync(
                    ledgerEntries,
                    ct);

                await _adjustmentRepository.SaveChangesAsync(ct);
                await _stockLedgerRepository.SaveChangesAsync(ct);

                return Map(adjustment);
            },
            cancellationToken);
    }

    private static InventoryAdjustmentResponse Map(
        InventoryAdjustment adjustment)
    {
        var lines = adjustment.Lines
            .Select(line => new InventoryAdjustmentLineResponse
            {
                Id = line.Id,
                InventoryItemId = line.InventoryItemId,
                WarehouseId = line.WarehouseId,
                WarehouseLocationId = line.WarehouseLocationId,
                Quantity = line.Quantity,
                UnitCost = line.UnitCost,
                LineTotal = line.LineTotal
            })
            .ToList();

        return new InventoryAdjustmentResponse
        {
            Id = adjustment.Id,
            CompanyId = adjustment.CompanyId,
            AdjustmentNumber = adjustment.AdjustmentNumber,
            WarehouseId = adjustment.WarehouseId,
            AdjustmentDateUtc = adjustment.AdjustmentDateUtc,
            AdjustmentType = adjustment.AdjustmentType,
            Reason = adjustment.Reason,
            CurrencyCode = adjustment.CurrencyCode,
            Status = adjustment.Status,
            PostedAtUtc = adjustment.PostedAtUtc,
            PostedByUserId = adjustment.PostedByUserId,
            JournalEntryId = adjustment.JournalEntryId,
            TotalValue = lines.Sum(x => x.LineTotal),
            Lines = lines
        };
    }
}

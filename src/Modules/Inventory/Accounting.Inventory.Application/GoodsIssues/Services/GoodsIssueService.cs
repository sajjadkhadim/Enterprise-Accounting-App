
using Accounting.Application.Abstractions;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.Inventory.Application.Accounting.Interfaces;
using Accounting.Inventory.Application.GoodsIssues.DTOs;
using Accounting.Inventory.Application.GoodsIssues.Interfaces;
using Accounting.Inventory.Domain.GoodsIssues.Entities;
using Accounting.Inventory.Domain.GoodsIssues.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;

namespace Accounting.Inventory.Application.GoodsIssues.Services;

public class GoodsIssueService : IGoodsIssueService
{
    private readonly IGoodsIssueRepository _issueRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IWarehouseLocationRepository _locationRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IGoodsIssueCostingService _costingService;
    private readonly IInventoryGlAccountMappingService _glMappingService;
    private readonly IInventoryJournalService _inventoryJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public GoodsIssueService(
        IGoodsIssueRepository issueRepository,
        IInventoryItemRepository itemRepository,
        IWarehouseRepository warehouseRepository,
        IWarehouseLocationRepository locationRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IGoodsIssueCostingService costingService,
        IInventoryGlAccountMappingService glMappingService,
        IInventoryJournalService inventoryJournalService,
        IUnitOfWork unitOfWork)
    {
        _issueRepository = issueRepository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _locationRepository = locationRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _costingService = costingService;
        _glMappingService = glMappingService;
        _inventoryJournalService = inventoryJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<GoodsIssueResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateGoodsIssueRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Lines == null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "A goods issue must contain at least one line.");

        var existing = await _issueRepository.GetByNumberAsync(
            tenantId, companyId, request.IssueNumber, ct);

        if (existing != null)
            throw new InvalidOperationException(
                "A goods issue with this issue number already exists.");

        var warehouse = await _warehouseRepository.GetByIdAsync(
            tenantId, companyId, request.WarehouseId, ct);

        if (warehouse == null || !warehouse.IsActive)
            throw new InvalidOperationException(
                "The warehouse does not exist or is inactive.");

        var issue = new GoodsIssue(
            tenantId,
            companyId,
            request.IssueNumber,
            request.WarehouseId,
            request.IssueDateUtc,
            request.IssueReason,
            request.CurrencyCode,
            request.ReferenceNumber);

        foreach (var lineRequest in request.Lines)
        {
            var item = await _itemRepository.GetByIdAsync(
                tenantId, companyId, lineRequest.InventoryItemId, ct);

            if (item == null || !item.IsActive)
                throw new InvalidOperationException(
                    $"Inventory item {lineRequest.InventoryItemId} does not exist or is inactive.");

            if (lineRequest.WarehouseLocationId.HasValue)
            {
                var location = await _locationRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.WarehouseId,
                    lineRequest.WarehouseLocationId.Value,
                    ct);

                if (location == null || !location.IsActive)
                    throw new InvalidOperationException(
                        $"Warehouse location {lineRequest.WarehouseLocationId} does not exist or is inactive.");
            }

            var line = new GoodsIssueLine(
                tenantId,
                companyId,
                issue.Id,
                lineRequest.InventoryItemId,
                request.WarehouseId,
                lineRequest.IssuedQuantity,
                lineRequest.UnitCost,
                lineRequest.WarehouseLocationId);

            issue.AddLine(line);
        }

        await _issueRepository.AddAsync(issue, ct);
        await _issueRepository.SaveChangesAsync(ct);

        return MapToResponse(issue);
    }

    public async Task<GoodsIssueResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid issueId,
        CancellationToken ct = default)
    {
        var issue = await _issueRepository.GetByIdAsync(
            tenantId, companyId, issueId, ct);

        return issue == null ? null : MapToResponse(issue);
    }

    public async Task<IReadOnlyList<GoodsIssueResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken ct = default)
    {
        var issues = await _issueRepository.GetAllAsync(
            tenantId, companyId, ct);

        return issues.Select(MapToResponse).ToList();
    }

    public async Task PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid issueId,
        Guid userId,
        CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(
            async transactionCt =>
            {
                if (accountingBookId == Guid.Empty)
                    throw new ArgumentException("Accounting book ID is required.");

                var issue = await _issueRepository.GetByIdAsync(
                    tenantId, companyId, issueId, transactionCt);

                if (issue == null)
                    throw new KeyNotFoundException("Goods issue was not found.");

                var mapping = await _glMappingService.GetAsync(
                    tenantId, companyId, accountingBookId);

                if (mapping == null || !mapping.IsActive)
                    throw new InvalidOperationException(
                        "An active inventory GL account mapping is required.");

                var existingEntries = await _stockLedgerRepository.GetBySourceAsync(
                    tenantId, companyId, "GoodsIssue", issue.Id, transactionCt);

                if (existingEntries.Count > 0)
                    throw new InvalidOperationException(
                        "Stock ledger entries already exist for this goods issue.");

                var hasDuplicateStockLines = issue.Lines
                    .GroupBy(x => new
                    {
                        x.InventoryItemId,
                        x.WarehouseLocationId
                    })
                    .Any(group => group.Count() > 1);

                if (hasDuplicateStockLines)
                    throw new InvalidOperationException(
                        "A goods issue cannot contain duplicate item and warehouse location lines. " +
                        "Combine their quantities into one line.");

                foreach (var line in issue.Lines)
                {
                    var availableQuantity =
                        await _stockLedgerRepository.GetOnHandQuantityAsync(
                            tenantId,
                            companyId,
                            line.InventoryItemId,
                            line.WarehouseId,
                            line.WarehouseLocationId,
                            transactionCt);

                    if (availableQuantity < line.IssuedQuantity)
                        throw new InvalidOperationException(
                            $"Insufficient stock for item {line.InventoryItemId}. " +
                            $"Available: {availableQuantity}, " +
                            $"Requested: {line.IssuedQuantity}.");
                }

                // Calculate actual issue costs using the book's costing policy.
                foreach (var line in issue.Lines)
                {
                    var costResult = await _costingService.CalculateCostAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        line.InventoryItemId,
                        line.WarehouseId,
                        line.WarehouseLocationId,
                        issue.IssueDateUtc,
                        line.IssuedQuantity,
                        issue.CurrencyCode,
                        transactionCt);

                    line.UpdateCost(costResult.UnitCost);
                }

                var totalIssueValue = issue.Lines.Sum(x => x.LineTotal);

                if (totalIssueValue <= 0)
                    throw new InvalidOperationException(
                        "Goods issue value must be greater than zero to create an accounting journal.");

                issue.Post(userId);

                // Create a balanced draft journal:
                // Debit Cost of Goods Sold.
                // Credit Inventory Asset.
                var journalId = await _inventoryJournalService.CreateDraftAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    userId,
                    DateOnly.FromDateTime(issue.IssueDateUtc),
                    $"Goods Issue {issue.IssueNumber}",
                    JournalType.General,
                    new[]
                    {
                    new InventoryJournalLineRequest(
                        mapping.CostOfGoodsSoldAccountId,
                        "Cost of goods sold",
                        totalIssueValue,
                        0m,
                        issue.CurrencyCode),

                    new InventoryJournalLineRequest(
                        mapping.InventoryAssetAccountId,
                        "Inventory issued",
                        0m,
                        totalIssueValue,
                        issue.CurrencyCode)
                    },
                    transactionCt);

                issue.LinkJournalEntry(journalId);

                // Record stock movements using calculated costs.
                foreach (var line in issue.Lines)
                {
                    var ledgerEntry = new InventoryStockLedgerEntry(
                        tenantId,
                        companyId,
                        line.InventoryItemId,
                        line.WarehouseId,
                        "GoodsIssue",
                        "GoodsIssue",
                        issue.Id,
                        $"{issue.IssueNumber}:{line.Id:D}",
                        issue.IssueDateUtc,
                        -line.IssuedQuantity,
                        line.UnitCost,
                        issue.CurrencyCode,
                        line.WarehouseLocationId);

                    await _stockLedgerRepository.AddAsync(
                        ledgerEntry, transactionCt);
                }

                await _issueRepository.SaveChangesAsync(transactionCt);
                await _stockLedgerRepository.SaveChangesAsync(transactionCt);

                return true;
            },
            ct);
    }



    private static GoodsIssueResponse MapToResponse(GoodsIssue issue)
    {
        return new GoodsIssueResponse
        {
            Id = issue.Id,
            CompanyId = issue.CompanyId,
            IssueNumber = issue.IssueNumber,
            WarehouseId = issue.WarehouseId,
            IssueDateUtc = issue.IssueDateUtc,
            IssueReason = issue.IssueReason,
            ReferenceNumber = issue.ReferenceNumber,
            CurrencyCode = issue.CurrencyCode,
            Status = issue.Status,
            PostedAtUtc = issue.PostedAtUtc,
            PostedByUserId = issue.PostedByUserId,
            JournalEntryId = issue.JournalEntryId,
            TotalValue = issue.Lines.Sum(x => x.LineTotal),
            Lines = issue.Lines.Select(x => new GoodsIssueLineResponse
            {
                Id = x.Id,
                InventoryItemId = x.InventoryItemId,
                WarehouseId = x.WarehouseId,
                WarehouseLocationId = x.WarehouseLocationId,
                IssuedQuantity = x.IssuedQuantity,
                UnitCost = x.UnitCost,
                LineTotal = x.LineTotal
            }).ToList()
        };
    }
}

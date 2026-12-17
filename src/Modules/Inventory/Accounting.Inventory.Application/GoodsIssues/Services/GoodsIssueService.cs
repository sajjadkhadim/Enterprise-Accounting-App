
using Accounting.Application.Abstractions;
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
    private readonly IUnitOfWork _unitOfWork;

    public GoodsIssueService(
        IGoodsIssueRepository issueRepository,
        IInventoryItemRepository itemRepository,
        IWarehouseRepository warehouseRepository,
        IWarehouseLocationRepository locationRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IUnitOfWork unitOfWork)
    {
        _issueRepository = issueRepository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _locationRepository = locationRepository;
        _stockLedgerRepository = stockLedgerRepository;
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
        Guid issueId,
        Guid userId,
        CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(
            async transactionCt =>
            {
                var issue = await _issueRepository.GetByIdAsync(
                    tenantId, companyId, issueId, transactionCt);

                if (issue == null)
                    throw new KeyNotFoundException(
                        "Goods issue was not found.");

                var existingEntries = await _stockLedgerRepository.GetBySourceAsync(
                    tenantId,
                    companyId,
                    "GoodsIssue",
                    issue.Id,
                    transactionCt);

                if (existingEntries.Count > 0)
                    throw new InvalidOperationException(
                        "Stock ledger entries already exist for this goods issue.");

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
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for item {line.InventoryItemId}. " +
                            $"Available: {availableQuantity}, " +
                            $"Requested: {line.IssuedQuantity}.");
                    }
                }

                issue.Post(userId);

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
                        $"{issue.IssueNumber}:{line.Id.ToString("D")}",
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


using Accounting.Application.Abstractions;
using Accounting.Inventory.Application.StockLedger.DTOs;
using Accounting.Inventory.Application.StockLedger.Interfaces;
using Accounting.Inventory.Domain.GoodsIssues.Interfaces;
using Accounting.Inventory.Domain.GoodsReceipts.Interfaces;
using Accounting.Inventory.Domain.OpeningBalances.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;

namespace Accounting.Inventory.Application.StockLedger.Services;

public sealed class StockLedgerBackfillService : IStockLedgerBackfillService
{
    private readonly IInventoryOpeningBalanceRepository _openingBalanceRepository;
    private readonly IGoodsReceiptRepository _receiptRepository;
    private readonly IGoodsIssueRepository _issueRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StockLedgerBackfillService(
        IInventoryOpeningBalanceRepository openingBalanceRepository,
        IGoodsReceiptRepository receiptRepository,
        IGoodsIssueRepository issueRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IUnitOfWork unitOfWork)
    {
        _openingBalanceRepository = openingBalanceRepository;
        _receiptRepository = receiptRepository;
        _issueRepository = issueRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockLedgerBackfillResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var response = new StockLedgerBackfillResponse();

                var openingBalances =
                    await _openingBalanceRepository.GetAllAsync(
                        tenantId, companyId, ct);

                foreach (var balance in openingBalances.Where(
                    x => x.Status == "Posted"))
                {
                    var existing = await _stockLedgerRepository.GetBySourceAsync(
                        tenantId, companyId, "OpeningBalance", balance.Id, ct);

                    if (existing.Any(x =>
                        x.SourceReference == balance.ReferenceNumber))
                        continue;

                    var entry = new InventoryStockLedgerEntry(
                        tenantId,
                        companyId,
                        balance.InventoryItemId,
                        balance.WarehouseId,
                        "OpeningBalance",
                        "OpeningBalance",
                        balance.Id,
                        balance.ReferenceNumber,
                        balance.OpeningDateUtc,
                        balance.OpeningQuantity,
                        balance.UnitCost,
                        balance.CurrencyCode,
                        balance.WarehouseLocationId);

                    await _stockLedgerRepository.AddAsync(entry, ct);
                    response.OpeningBalanceEntriesCreated++;
                }

                var receipts = await _receiptRepository.GetAllAsync(
                    tenantId, companyId, ct);

                foreach (var receipt in receipts.Where(
                    x => x.Status == "Posted"))
                {
                    var existing = await _stockLedgerRepository.GetBySourceAsync(
                        tenantId, companyId, "GoodsReceipt", receipt.Id, ct);

                    var existingReferences = existing
                        .Select(x => x.SourceReference)
                        .ToHashSet(StringComparer.Ordinal);

                    foreach (var line in receipt.Lines)
                    {
                        var sourceReference =
                            $"{receipt.ReceiptNumber}:{line.Id.ToString("D")}";

                        if (existingReferences.Contains(sourceReference))
                            continue;

                        var entry = new InventoryStockLedgerEntry(
                            tenantId,
                            companyId,
                            line.InventoryItemId,
                            line.WarehouseId,
                            "GoodsReceipt",
                            "GoodsReceipt",
                            receipt.Id,
                            sourceReference,
                            receipt.ReceiptDateUtc,
                            line.ReceivedQuantity,
                            line.UnitCost,
                            receipt.CurrencyCode,
                            line.WarehouseLocationId);

                        await _stockLedgerRepository.AddAsync(entry, ct);
                        response.GoodsReceiptEntriesCreated++;
                    }
                }

                var issues = await _issueRepository.GetAllAsync(
                    tenantId, companyId, ct);

                foreach (var issue in issues.Where(
                    x => x.Status == "Posted"))
                {
                    var existing = await _stockLedgerRepository.GetBySourceAsync(
                        tenantId, companyId, "GoodsIssue", issue.Id, ct);

                    var existingReferences = existing
                        .Select(x => x.SourceReference)
                        .ToHashSet(StringComparer.Ordinal);

                    foreach (var line in issue.Lines)
                    {
                        var sourceReference =
                            $"{issue.IssueNumber}:{line.Id}";

                        if (existingReferences.Contains(sourceReference))
                            continue;

                        var entry = new InventoryStockLedgerEntry(
                            tenantId,
                            companyId,
                            line.InventoryItemId,
                            line.WarehouseId,
                            "GoodsIssue",
                            "GoodsIssue",
                            issue.Id,
                            sourceReference,
                            issue.IssueDateUtc,
                            -line.IssuedQuantity,
                            line.UnitCost,
                            issue.CurrencyCode,
                            line.WarehouseLocationId);

                        await _stockLedgerRepository.AddAsync(entry, ct);
                        response.GoodsIssueEntriesCreated++;
                    }
                }

                await _stockLedgerRepository.SaveChangesAsync(ct);

                return response;
            },
            cancellationToken);
    }
}


using Accounting.AccountsPayable.Domain.CreditNotes.Enums;
using Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.Inventory.Application.Accounting.Interfaces;
using Accounting.Inventory.Application.PurchaseReturns.DTOs;
using Accounting.Inventory.Application.PurchaseReturns.Interfaces;
using Accounting.Inventory.Domain.GoodsReceipts.Interfaces;
using Accounting.Inventory.Domain.PurchaseReturns.Entities;
using Accounting.Inventory.Domain.PurchaseReturns.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Entities;
using Accounting.Inventory.Domain.StockLedger.Interfaces;

namespace Accounting.Inventory.Application.PurchaseReturns.Services;

public sealed class PurchaseReturnService : IPurchaseReturnService
{
    private readonly IPurchaseReturnRepository _returnRepository;
    private readonly IGoodsReceiptRepository _goodsReceiptRepository;
    private readonly ISupplierCreditNoteRepository _creditNoteRepository;
    private readonly IInventoryStockLedgerRepository _stockLedgerRepository;
    private readonly IInventoryGlAccountMappingService _glMappingService;
    private readonly IInventoryJournalService _journalService;
    private readonly IUnitOfWork _unitOfWork;

    public PurchaseReturnService(
        IPurchaseReturnRepository returnRepository,
        IGoodsReceiptRepository goodsReceiptRepository,
        ISupplierCreditNoteRepository creditNoteRepository,
        IInventoryStockLedgerRepository stockLedgerRepository,
        IInventoryGlAccountMappingService glMappingService,
        IInventoryJournalService journalService,
        IUnitOfWork unitOfWork)
    {
        _returnRepository = returnRepository;
        _goodsReceiptRepository = goodsReceiptRepository;
        _creditNoteRepository = creditNoteRepository;
        _stockLedgerRepository = stockLedgerRepository;
        _glMappingService = glMappingService;
        _journalService = journalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseReturnResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreatePurchaseReturnRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company are required.");

        if (string.IsNullOrWhiteSpace(request.ReturnNumber))
            throw new ArgumentException("Return number is required.");

        if (request.GoodsReceiptId == Guid.Empty)
            throw new ArgumentException("Goods receipt is required.");

        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "At least one return line is required.");

        var existing = await _returnRepository.GetByNumberAsync(
            tenantId,
            companyId,
            request.ReturnNumber.Trim(),
            cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                "A purchase return with this number already exists.");

        var receipt = await _goodsReceiptRepository.GetByIdAsync(
            tenantId,
            companyId,
            request.GoodsReceiptId,
            cancellationToken);

        if (receipt is null)
            throw new KeyNotFoundException("Goods receipt was not found.");

        if (receipt.Status != "Posted")
            throw new InvalidOperationException(
                "Only posted goods receipts can be returned.");

        if (request.WarehouseId != receipt.WarehouseId)
            throw new InvalidOperationException(
                "Return warehouse must match the original goods receipt.");

        if (!string.Equals(
                request.CurrencyCode,
                receipt.CurrencyCode,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "Return currency must match the goods receipt currency.");

        if (request.Lines
            .GroupBy(x => x.GoodsReceiptLineId)
            .Any(g => g.Count() > 1))
            throw new InvalidOperationException(
                "A goods receipt line cannot appear more than once.");

        var purchaseReturn = new PurchaseReturn(
            tenantId,
            companyId,
            receipt.Id,
            request.ReturnNumber,
            request.ReturnDateUtc,
            receipt.WarehouseId,
            receipt.CurrencyCode);

        var postedReturns = await _returnRepository.GetByGoodsReceiptAsync(
            tenantId,
            companyId,
            receipt.Id,
            cancellationToken);

        foreach (var requestedLine in request.Lines)
        {
            var receiptLine = receipt.Lines.SingleOrDefault(
                x => x.Id == requestedLine.GoodsReceiptLineId);

            if (receiptLine is null)
                throw new InvalidOperationException(
                    "A return line does not belong to the selected goods receipt.");

            var previouslyReturned = postedReturns
                .SelectMany(x => x.Lines)
                .Where(x => x.GoodsReceiptLineId == receiptLine.Id)
                .Sum(x => x.ReturnQuantity);

            var remainingQuantity =
                receiptLine.ReceivedQuantity - previouslyReturned;

            if (requestedLine.ReturnQuantity <= 0)
                throw new InvalidOperationException(
                    "Return quantity must be greater than zero.");

            if (requestedLine.ReturnQuantity > remainingQuantity)
                throw new InvalidOperationException(
                    $"Return quantity exceeds the remaining quantity for receipt line {receiptLine.Id}.");

            purchaseReturn.AddLine(new PurchaseReturnLine(
                tenantId,
                companyId,
                receiptLine.Id,
                receiptLine.InventoryItemId,
                receiptLine.WarehouseId,
                requestedLine.ReturnQuantity,
                receiptLine.UnitCost,
                receiptLine.WarehouseLocationId));
        }

        if (request.SupplierCreditNoteId.HasValue)
        {
            var creditNote = await _creditNoteRepository.GetByIdAsync(
                request.SupplierCreditNoteId.Value,
                tenantId,
                companyId,
                cancellationToken);

            if (creditNote is null)
                throw new KeyNotFoundException(
                    "Supplier credit note was not found.");

            if (creditNote.SupplierId != receipt.SupplierId)
                throw new InvalidOperationException(
                    "Supplier credit note supplier does not match the goods receipt supplier.");

            if (!string.Equals(
                    creditNote.CurrencyCode,
                    receipt.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Supplier credit note currency does not match the goods receipt currency.");

            if (creditNote.Status == SupplierCreditNoteStatus.Rejected ||
                creditNote.Status == SupplierCreditNoteStatus.Voided)
                throw new InvalidOperationException(
                    "Rejected or voided supplier credit notes cannot be linked.");

            purchaseReturn.LinkSupplierCreditNote(creditNote.Id);
        }

        await _returnRepository.AddAsync(
            purchaseReturn,
            cancellationToken);

        await _returnRepository.SaveChangesAsync(cancellationToken);

        return Map(purchaseReturn);
    }

    public async Task<PurchaseReturnResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseReturnId,
        CancellationToken cancellationToken = default)
    {
        var purchaseReturn = await _returnRepository.GetByIdAsync(
            tenantId,
            companyId,
            purchaseReturnId,
            cancellationToken);

        if (purchaseReturn is null)
            throw new KeyNotFoundException("Purchase return was not found.");

        return Map(purchaseReturn);
    }

    public async Task<IReadOnlyList<PurchaseReturnResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var returns = await _returnRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        return returns.Select(Map).ToList();
    }

    public async Task PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid purchaseReturnId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty || userId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book and user are required.");

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var purchaseReturn = await _returnRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    purchaseReturnId,
                    ct);

                if (purchaseReturn is null)
                    throw new KeyNotFoundException(
                        "Purchase return was not found.");

                if (purchaseReturn.Status != "Draft")
                    throw new InvalidOperationException(
                        "Only draft purchase returns can be posted.");

                if (purchaseReturn.JournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "This purchase return already has a journal entry.");

                var receipt = await _goodsReceiptRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    purchaseReturn.GoodsReceiptId,
                    ct);

                if (receipt is null || receipt.Status != "Posted")
                    throw new InvalidOperationException(
                        "The original posted goods receipt could not be found.");

                var postedReturns = await _returnRepository.GetByGoodsReceiptAsync(
                    tenantId,
                    companyId,
                    receipt.Id,
                    ct);

                foreach (var returnLine in purchaseReturn.Lines)
                {
                    var receiptLine = receipt.Lines.SingleOrDefault(
                        x => x.Id == returnLine.GoodsReceiptLineId);

                    if (receiptLine is null)
                        throw new InvalidOperationException(
                            "The original goods receipt line was not found.");

                    var previouslyReturned = postedReturns
                        .SelectMany(x => x.Lines)
                        .Where(x => x.GoodsReceiptLineId == receiptLine.Id)
                        .Sum(x => x.ReturnQuantity);

                    var remainingQuantity =
                        receiptLine.ReceivedQuantity - previouslyReturned;

                    if (returnLine.ReturnQuantity > remainingQuantity)
                        throw new InvalidOperationException(
                            "The return quantity exceeds the remaining returnable quantity.");

                    var onHand = await _stockLedgerRepository.GetOnHandQuantityAsync(
                        tenantId,
                        companyId,
                        returnLine.InventoryItemId,
                        returnLine.WarehouseId,
                        returnLine.WarehouseLocationId,
                        ct);

                    if (onHand < returnLine.ReturnQuantity)
                        throw new InvalidOperationException(
                            $"Insufficient stock for inventory item {returnLine.InventoryItemId}.");

                    if (returnLine.UnitCost != receiptLine.UnitCost)
                        throw new InvalidOperationException(
                            "Return unit cost does not match the original receipt line.");
                }

                var existingLedgerEntries =
                    await _stockLedgerRepository.GetBySourceAsync(
                        tenantId,
                        companyId,
                        "PurchaseReturn",
                        purchaseReturn.Id,
                        ct);

                if (existingLedgerEntries.Count > 0)
                    throw new InvalidOperationException(
                        "Stock ledger entries already exist for this purchase return.");

                var mapping = await _glMappingService.GetAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    ct);

                if (mapping is null || !mapping.IsActive)
                    throw new InvalidOperationException(
                        "An active inventory GL account mapping is required.");

                var returnValue = purchaseReturn.TotalValue;

                if (returnValue <= 0)
                    throw new InvalidOperationException(
                        "Purchase return value must be greater than zero.");

                purchaseReturn.Post(userId);

                var journalId = await _journalService.CreateDraftAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    userId,
                    DateOnly.FromDateTime(purchaseReturn.ReturnDateUtc),
                    $"Purchase Return {purchaseReturn.ReturnNumber}",
                    JournalType.Purchase,
                    new[]
                    {
                        new InventoryJournalLineRequest(
                            mapping.PurchaseReturnClearingAccountId,
                            $"Purchase return clearing - {purchaseReturn.ReturnNumber}",
                            returnValue,
                            0m,
                            purchaseReturn.CurrencyCode),

                        new InventoryJournalLineRequest(
                            mapping.InventoryAssetAccountId,
                            $"Inventory reduction - {purchaseReturn.ReturnNumber}",
                            0m,
                            returnValue,
                            purchaseReturn.CurrencyCode)
                    },
                    ct);

                purchaseReturn.LinkJournalEntry(journalId);

                var ledgerEntries = purchaseReturn.Lines.Select(line =>
                    new InventoryStockLedgerEntry(
                        tenantId,
                        companyId,
                        line.InventoryItemId,
                        line.WarehouseId,
                        "PurchaseReturn",
                        "PurchaseReturn",
                        purchaseReturn.Id,
                        $"{purchaseReturn.ReturnNumber}:{line.Id:D}",
                        purchaseReturn.ReturnDateUtc,
                        -line.ReturnQuantity,
                        line.UnitCost,
                        purchaseReturn.CurrencyCode,
                        line.WarehouseLocationId))
                    .ToList();

                await _stockLedgerRepository.AddRangeAsync(
                    ledgerEntries,
                    ct);

                await _returnRepository.SaveChangesAsync(ct);
                await _stockLedgerRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }

    private static PurchaseReturnResponse Map(
        PurchaseReturn purchaseReturn)
    {
        return new PurchaseReturnResponse
        {
            Id = purchaseReturn.Id,
            CompanyId = purchaseReturn.CompanyId,
            GoodsReceiptId = purchaseReturn.GoodsReceiptId,
            ReturnNumber = purchaseReturn.ReturnNumber,
            WarehouseId = purchaseReturn.WarehouseId,
            ReturnDateUtc = purchaseReturn.ReturnDateUtc,
            CurrencyCode = purchaseReturn.CurrencyCode,
            Status = purchaseReturn.Status,
            PostedAtUtc = purchaseReturn.PostedAtUtc,
            PostedByUserId = purchaseReturn.PostedByUserId,
            SupplierCreditNoteId = purchaseReturn.SupplierCreditNoteId,
            JournalEntryId = purchaseReturn.JournalEntryId,
            TotalQuantity = purchaseReturn.TotalQuantity,
            TotalValue = purchaseReturn.TotalValue,
            Lines = purchaseReturn.Lines.Select(line =>
                new PurchaseReturnLineResponse
                {
                    Id = line.Id,
                    GoodsReceiptLineId = line.GoodsReceiptLineId,
                    InventoryItemId = line.InventoryItemId,
                    WarehouseId = line.WarehouseId,
                    WarehouseLocationId = line.WarehouseLocationId,
                    ReturnQuantity = line.ReturnQuantity,
                    UnitCost = line.UnitCost,
                    LineTotal = line.LineTotal
                }).ToList()
        };
    }
}

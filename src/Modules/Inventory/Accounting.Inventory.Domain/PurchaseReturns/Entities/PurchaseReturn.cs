
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.PurchaseReturns.Entities;

public sealed class PurchaseReturn : TenantEntity
{
    private readonly List<PurchaseReturnLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public Guid GoodsReceiptId { get; private set; }

    public string ReturnNumber { get; private set; } = string.Empty;
    public DateTime ReturnDateUtc { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string CurrencyCode { get; private set; } = "AED";

    public string Status { get; private set; } = "Draft";

    public DateTime? PostedAtUtc { get; private set; }
    public Guid? PostedByUserId { get; private set; }

    public Guid? SupplierCreditNoteId { get; private set; }
    public Guid? JournalEntryId { get; private set; }

    public IReadOnlyCollection<PurchaseReturnLine> Lines =>
        _lines.AsReadOnly();

    public decimal TotalQuantity =>
        _lines.Sum(x => x.ReturnQuantity);

    public decimal TotalValue =>
        _lines.Sum(x => x.LineTotal);

    private PurchaseReturn()
    {
    }

    public PurchaseReturn(
        Guid tenantId,
        Guid companyId,
        Guid goodsReceiptId,
        string returnNumber,
        DateTime returnDateUtc,
        Guid warehouseId,
        string currencyCode = "AED")
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (goodsReceiptId == Guid.Empty)
            throw new ArgumentException("Goods receipt is required.");

        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse is required.");

        if (string.IsNullOrWhiteSpace(returnNumber))
            throw new ArgumentException("Return number is required.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        CompanyId = companyId;
        GoodsReceiptId = goodsReceiptId;
        ReturnNumber = returnNumber.Trim();
        ReturnDateUtc = returnDateUtc;
        WarehouseId = warehouseId;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
    }

    public void AddLine(PurchaseReturnLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft purchase returns can be modified.");

        if (line.WarehouseId != WarehouseId)
            throw new InvalidOperationException(
                "Return line warehouse must match the return warehouse.");

        if (_lines.Any(x =>
                x.GoodsReceiptLineId == line.GoodsReceiptLineId))
        {
            throw new InvalidOperationException(
                "A goods receipt line cannot appear twice in a purchase return.");
        }

        line.SetPurchaseReturnId(Id);
        _lines.Add(line);

    }

    public void RemoveLine(Guid lineId)
    {
        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft purchase returns can be modified.");

        var line = _lines.SingleOrDefault(x => x.Id == lineId);

        if (line is null)
            throw new KeyNotFoundException(
                "Purchase return line was not found.");

        _lines.Remove(line);
    }

    public void Post(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft purchase returns can be posted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "A purchase return must contain at least one line.");

        if (TotalValue <= 0)
            throw new InvalidOperationException(
                "Purchase return value must be greater than zero.");

        Status = "Posted";
        PostedAtUtc = DateTime.UtcNow;
        PostedByUserId = userId;
    }

    public void LinkSupplierCreditNote(Guid creditNoteId)
    {
        if (creditNoteId == Guid.Empty)
            throw new ArgumentException(
                "Supplier credit note ID is required.");

        if (Status != "Draft")
            throw new InvalidOperationException(
                "Supplier credit note must be linked before posting.");

        if (SupplierCreditNoteId.HasValue)
            throw new InvalidOperationException(
                "A supplier credit note is already linked.");

        SupplierCreditNoteId = creditNoteId;
    }

    public void LinkJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Journal entry ID is required.");

        if (Status != "Posted")
            throw new InvalidOperationException(
                "Only posted purchase returns can be linked to a journal.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already linked.");

        JournalEntryId = journalEntryId;
    }

    public void Void()
    {
        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft purchase returns can be voided.");

        Status = "Void";
    }
}

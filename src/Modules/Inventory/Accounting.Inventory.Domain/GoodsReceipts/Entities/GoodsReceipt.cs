
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.GoodsReceipts.Entities;

public sealed class GoodsReceipt : TenantEntity
{
    private readonly List<GoodsReceiptLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public Guid SupplierId { get; private set; }

    public string ReceiptNumber { get; private set; } = string.Empty;
    public string? SupplierName { get; private set; }
    public string? SupplierReference { get; private set; }

    public Guid WarehouseId { get; private set; }
    public DateTime ReceiptDateUtc { get; private set; }
    public string CurrencyCode { get; private set; } = "AED";

    public string Status { get; private set; } = "Draft";
    public DateTime? PostedAtUtc { get; private set; }
    public Guid? PostedByUserId { get; private set; }

    public Guid? JournalEntryId { get; private set; }
    public Guid? PurchaseOrderId { get; private set; }

    public IReadOnlyCollection<GoodsReceiptLine> Lines =>
        _lines.AsReadOnly();

    private GoodsReceipt() { }

    public GoodsReceipt(
        Guid tenantId,
        Guid companyId,
        Guid supplierId,
        string receiptNumber,
        Guid warehouseId,
        DateTime receiptDateUtc,
        string currencyCode = "AED",
        string? supplierName = null,
        string? supplierReference = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException(
                "Company is required.", nameof(companyId));

        if (supplierId == Guid.Empty)
            throw new ArgumentException(
                "Supplier is required.", nameof(supplierId));

        if (warehouseId == Guid.Empty)
            throw new ArgumentException(
                "Warehouse is required.", nameof(warehouseId));

        if (string.IsNullOrWhiteSpace(receiptNumber))
            throw new ArgumentException(
                "Receipt number is required.", nameof(receiptNumber));

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException(
                "Currency code is required.", nameof(currencyCode));

        CompanyId = companyId;
        SupplierId = supplierId;

        ReceiptNumber = receiptNumber.Trim();
        WarehouseId = warehouseId;
        ReceiptDateUtc = receiptDateUtc;

        CurrencyCode = currencyCode.Trim().ToUpperInvariant();

        SupplierName = string.IsNullOrWhiteSpace(supplierName)
            ? null
            : supplierName.Trim();

        SupplierReference = string.IsNullOrWhiteSpace(supplierReference)
            ? null
            : supplierReference.Trim();
    }

    public void AddLine(GoodsReceiptLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft receipts can be modified.");

        if (line.WarehouseId != WarehouseId)
            throw new InvalidOperationException(
                "Receipt line warehouse must match the receipt warehouse.");

        if (_lines.Any(x =>
            x.InventoryItemId == line.InventoryItemId &&
            x.WarehouseLocationId == line.WarehouseLocationId))
        {
            throw new InvalidOperationException(
                "The same inventory item and location cannot appear twice.");
        }

        _lines.Add(line);
    }

    public void Post(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID is required.", nameof(userId));

        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft receipts can be posted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "A goods receipt must contain at least one line before posting.");

        Status = "Posted";
        PostedAtUtc = DateTime.UtcNow;
        PostedByUserId = userId;
    }

    public void LinkJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Journal entry ID is required.",
                nameof(journalEntryId));

        if (Status != "Posted")
            throw new InvalidOperationException(
                "Only posted goods receipts can be linked to a journal.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already linked to this goods receipt.");

        JournalEntryId = journalEntryId;
    }

    public void LinkPurchaseOrder(Guid purchaseOrderId)
    {
        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft receipts can be linked to a purchase order.");

        if (purchaseOrderId == Guid.Empty)
            throw new ArgumentException(
                "Purchase order ID is required.",
                nameof(purchaseOrderId));

        if (PurchaseOrderId.HasValue)
            throw new InvalidOperationException(
                "A purchase order is already linked to this receipt.");

        PurchaseOrderId = purchaseOrderId;
    }
}

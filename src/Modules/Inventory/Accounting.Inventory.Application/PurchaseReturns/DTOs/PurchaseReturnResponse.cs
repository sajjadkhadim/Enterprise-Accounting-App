namespace Accounting.Inventory.Application.PurchaseReturns.DTOs;

public sealed class PurchaseReturnResponse
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public Guid GoodsReceiptId { get; set; }

    public string ReturnNumber { get; set; } = string.Empty;

    public Guid WarehouseId { get; set; }

    public DateTime ReturnDateUtc { get; set; }

    public string CurrencyCode { get; set; } = "AED";

    public string Status { get; set; } = "Draft";

    public DateTime? PostedAtUtc { get; set; }

    public Guid? PostedByUserId { get; set; }

    public Guid? SupplierCreditNoteId { get; set; }

    public Guid? JournalEntryId { get; set; }

    public decimal TotalQuantity { get; set; }

    public decimal TotalValue { get; set; }

    public List<PurchaseReturnLineResponse> Lines { get; set; } = [];
}
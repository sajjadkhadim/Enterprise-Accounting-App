namespace Accounting.Inventory.Application.PurchaseReturns.DTOs;

public sealed class CreatePurchaseReturnRequest
{
    public string ReturnNumber { get; set; } = string.Empty;

    public Guid GoodsReceiptId { get; set; }
    public Guid? SupplierCreditNoteId { get; set; }

    public Guid WarehouseId { get; set; }

    public DateTime ReturnDateUtc { get; set; }

    public string CurrencyCode { get; set; } = "AED";

    public List<CreatePurchaseReturnLineRequest> Lines { get; set; } = [];
}
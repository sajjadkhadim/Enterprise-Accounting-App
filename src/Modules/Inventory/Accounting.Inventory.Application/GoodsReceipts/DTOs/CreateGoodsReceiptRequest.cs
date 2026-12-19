namespace Accounting.Inventory.Application.GoodsReceipts.DTOs;

public sealed class CreateGoodsReceiptRequest
{
    public string ReceiptNumber { get; set; } = string.Empty;

    public Guid SupplierId { get; set; }
    public string? SupplierName { get; set; }

    public string? SupplierReference { get; set; }

    public Guid WarehouseId { get; set; }

    public DateTime ReceiptDateUtc { get; set; }

    public string CurrencyCode { get; set; } = "AED";
    public Guid? PurchaseOrderId { get; set; }

    public List<CreateGoodsReceiptLineRequest> Lines { get; set; } = [];
}
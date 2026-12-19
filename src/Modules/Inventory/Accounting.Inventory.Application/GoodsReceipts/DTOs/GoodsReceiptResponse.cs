using Accounting.Inventory.Application.GoodsReceipts.DTOs;

namespace Accounting.Inventory.Application.GoodsReceipts.DTOs;

public sealed class GoodsReceiptResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public string? SupplierReference { get; set; }
    public Guid WarehouseId { get; set; }
    public DateTime ReceiptDateUtc { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public string Status { get; set; } = "Draft";
    public DateTime? PostedAtUtc { get; set; }
    public Guid? PostedByUserId { get; set; }
    public Guid? JournalEntryId { get; set; }
    public Guid? PurchaseOrderId { get; set; }
    public decimal TotalValue { get; set; }
    public List<GoodsReceiptLineResponse> Lines { get; set; } = [];
}
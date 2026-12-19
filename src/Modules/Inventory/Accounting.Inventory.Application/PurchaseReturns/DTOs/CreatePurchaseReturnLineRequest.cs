namespace Accounting.Inventory.Application.PurchaseReturns.DTOs;

public sealed class CreatePurchaseReturnLineRequest
{
    public Guid GoodsReceiptLineId { get; set; }

    public decimal ReturnQuantity { get; set; }
}
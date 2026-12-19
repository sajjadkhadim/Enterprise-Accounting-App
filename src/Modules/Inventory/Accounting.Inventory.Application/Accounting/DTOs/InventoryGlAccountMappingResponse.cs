namespace Accounting.Inventory.Application.Accounting.DTOs;

public sealed class InventoryGlAccountMappingResponse
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public Guid AccountingBookId { get; set; }

    public Guid InventoryAssetAccountId { get; set; }

    public Guid CostOfGoodsSoldAccountId { get; set; }

    public Guid GoodsReceivedNotInvoicedAccountId { get; set; }

    public Guid InventoryAdjustmentGainAccountId { get; set; }

    public Guid InventoryAdjustmentLossAccountId { get; set; }

    public Guid OpeningBalanceClearingAccountId { get; set; }

    public Guid PurchaseReturnClearingAccountId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}
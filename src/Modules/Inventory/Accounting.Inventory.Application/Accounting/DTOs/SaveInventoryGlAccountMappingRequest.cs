namespace Accounting.Inventory.Application.Accounting.DTOs;

public sealed class SaveInventoryGlAccountMappingRequest
{
    public Guid AccountingBookId { get; set; }

    public Guid InventoryAssetAccountId { get; set; }

    public Guid CostOfGoodsSoldAccountId { get; set; }

    public Guid GoodsReceivedNotInvoicedAccountId { get; set; }

    public Guid InventoryAdjustmentGainAccountId { get; set; }

    public Guid InventoryAdjustmentLossAccountId { get; set; }

    public Guid OpeningBalanceClearingAccountId { get; set; }

    public Guid PurchaseReturnClearingAccountId { get; set; }
}
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.Accounting.Entities;

public sealed class InventoryGlAccountMapping : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public Guid AccountingBookId { get; private set; }

    public Guid InventoryAssetAccountId { get; private set; }

    public Guid CostOfGoodsSoldAccountId { get; private set; }

    public Guid GoodsReceivedNotInvoicedAccountId { get; private set; }

    public Guid InventoryAdjustmentGainAccountId { get; private set; }

    public Guid InventoryAdjustmentLossAccountId { get; private set; }

    public Guid OpeningBalanceClearingAccountId { get; private set; }
    public Guid PurchaseReturnClearingAccountId { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    private InventoryGlAccountMapping()
    {
    }

    public InventoryGlAccountMapping(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid inventoryAssetAccountId,
        Guid costOfGoodsSoldAccountId,
        Guid goodsReceivedNotInvoicedAccountId,
        Guid inventoryAdjustmentGainAccountId,
        Guid inventoryAdjustmentLossAccountId,
        Guid openingBalanceClearingAccountId,
        Guid purchaseReturnClearingAccountId)
        : base(tenantId)
    {
        ValidateRequiredIds(
            companyId,
            accountingBookId,
            inventoryAssetAccountId,
            costOfGoodsSoldAccountId,
            goodsReceivedNotInvoicedAccountId,
            inventoryAdjustmentGainAccountId,
            inventoryAdjustmentLossAccountId,
            openingBalanceClearingAccountId,
            purchaseReturnClearingAccountId);

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        InventoryAssetAccountId = inventoryAssetAccountId;
        CostOfGoodsSoldAccountId = costOfGoodsSoldAccountId;
        GoodsReceivedNotInvoicedAccountId =
            goodsReceivedNotInvoicedAccountId;
        InventoryAdjustmentGainAccountId =
            inventoryAdjustmentGainAccountId;
        InventoryAdjustmentLossAccountId =
            inventoryAdjustmentLossAccountId;
        OpeningBalanceClearingAccountId =
            openingBalanceClearingAccountId;
        PurchaseReturnClearingAccountId = 
            purchaseReturnClearingAccountId;    

        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAccounts(
        Guid inventoryAssetAccountId,
        Guid costOfGoodsSoldAccountId,
        Guid goodsReceivedNotInvoicedAccountId,
        Guid inventoryAdjustmentGainAccountId,
        Guid inventoryAdjustmentLossAccountId,
        Guid openingBalanceClearingAccountId,
        Guid purchaseReturnClearingAccountId)
    {
        ValidateRequiredIds(
            CompanyId,
            AccountingBookId,
            inventoryAssetAccountId,
            costOfGoodsSoldAccountId,
            goodsReceivedNotInvoicedAccountId,
            inventoryAdjustmentGainAccountId,
            inventoryAdjustmentLossAccountId,
            openingBalanceClearingAccountId,
            purchaseReturnClearingAccountId);

        InventoryAssetAccountId = inventoryAssetAccountId;
        CostOfGoodsSoldAccountId = costOfGoodsSoldAccountId;
        GoodsReceivedNotInvoicedAccountId =
            goodsReceivedNotInvoicedAccountId;
        InventoryAdjustmentGainAccountId =
            inventoryAdjustmentGainAccountId;
        InventoryAdjustmentLossAccountId =
            inventoryAdjustmentLossAccountId;
        OpeningBalanceClearingAccountId =
            openingBalanceClearingAccountId;
        PurchaseReturnClearingAccountId = 
            purchaseReturnClearingAccountId; 

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void ValidateRequiredIds(
        Guid companyId,
        Guid accountingBookId,
        Guid inventoryAssetAccountId,
        Guid costOfGoodsSoldAccountId,
        Guid goodsReceivedNotInvoicedAccountId,
        Guid inventoryAdjustmentGainAccountId,
        Guid inventoryAdjustmentLossAccountId,
        Guid openingBalanceClearingAccountId,
         Guid purchaseReturnClearingAccountId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            inventoryAssetAccountId == Guid.Empty ||
            costOfGoodsSoldAccountId == Guid.Empty ||
            goodsReceivedNotInvoicedAccountId == Guid.Empty ||
            inventoryAdjustmentGainAccountId == Guid.Empty ||
            inventoryAdjustmentLossAccountId == Guid.Empty ||
            openingBalanceClearingAccountId == Guid.Empty ||
            purchaseReturnClearingAccountId == Guid.Empty)
        {
            throw new ArgumentException(
                "Company, accounting book, and all GL account IDs are required.");
        }
    }
}
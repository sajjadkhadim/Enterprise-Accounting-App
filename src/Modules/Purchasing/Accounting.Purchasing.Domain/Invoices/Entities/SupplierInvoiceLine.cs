
namespace Accounting.Purchasing.Domain.Invoices.Entities;

public sealed class SupplierInvoiceLine
{
    public Guid Id { get; private set; }

    public int LineNumber { get; private set; }

    public Guid? PurchaseOrderLineId { get; private set; }
    public Guid? InventoryItemId { get; private set; }
    public Guid? AccountId { get; private set; }

    public string ItemDescription { get; private set; } = string.Empty;
    public string? ItemCode { get; private set; }

    public decimal InvoicedQuantity { get; private set; }
    public string UnitOfMeasure { get; private set; } = string.Empty;

    public decimal UnitPrice { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public decimal TaxPercentage { get; private set; }

    public decimal Subtotal => decimal.Round(
        InvoicedQuantity * UnitPrice, 4);

    public decimal DiscountAmount => decimal.Round(
        Subtotal * DiscountPercentage / 100m, 4);

    public decimal TaxableAmount => Subtotal - DiscountAmount;

    public decimal TaxAmount => decimal.Round(
        TaxableAmount * TaxPercentage / 100m, 4);

    public decimal LineTotal => decimal.Round(
        TaxableAmount + TaxAmount, 4);

    private SupplierInvoiceLine()
    {
    }

    public SupplierInvoiceLine(
        int lineNumber,
        string itemDescription,
        decimal invoicedQuantity,
        string unitOfMeasure,
        decimal unitPrice,
        decimal discountPercentage = 0,
        decimal taxPercentage = 0,
        Guid? purchaseOrderLineId = null,
        Guid? inventoryItemId = null,
        Guid? accountId = null,
        string? itemCode = null)
    {
        if (lineNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(lineNumber));

        if (string.IsNullOrWhiteSpace(itemDescription))
            throw new ArgumentException("Item description is required.");

        if (invoicedQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(invoicedQuantity));

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure is required.");

        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice));

        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentOutOfRangeException(nameof(discountPercentage));

        if (taxPercentage < 0 || taxPercentage > 100)
            throw new ArgumentOutOfRangeException(nameof(taxPercentage));

        if (purchaseOrderLineId == Guid.Empty)
            throw new ArgumentException("Purchase order line ID cannot be empty.");

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item ID cannot be empty.");

        if (accountId == Guid.Empty)
            throw new ArgumentException("Account ID cannot be empty.");

        Id = Guid.NewGuid();
        LineNumber = lineNumber;

        ItemDescription = itemDescription.Trim();
        ItemCode = string.IsNullOrWhiteSpace(itemCode)
            ? null
            : itemCode.Trim();

        InvoicedQuantity = decimal.Round(invoicedQuantity, 4);
        UnitOfMeasure = unitOfMeasure.Trim();

        UnitPrice = decimal.Round(unitPrice, 4);
        DiscountPercentage = discountPercentage;
        TaxPercentage = taxPercentage;

        PurchaseOrderLineId = purchaseOrderLineId;
        InventoryItemId = inventoryItemId;
        AccountId = accountId;
    }
}

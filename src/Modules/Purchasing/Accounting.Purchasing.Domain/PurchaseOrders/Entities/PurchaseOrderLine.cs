
namespace Accounting.Purchasing.Domain.PurchaseOrders.Entities;

public sealed class PurchaseOrderLine
{
    public Guid Id { get; private set; }
    public int LineNumber { get; private set; }
    public Guid? InventoryItemId { get; private set; }
    public string ItemDescription { get; private set; } = string.Empty;
    public string? ItemCode { get; private set; }
    public decimal OrderedQuantity { get; private set; }
    public decimal ReceivedQuantity { get; private set; }
    public string UnitOfMeasure { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public decimal TaxPercentage { get; private set; }
    public DateTime? ExpectedDeliveryDateUtc { get; private set; }
    public string? Notes { get; private set; }

    public decimal Subtotal => OrderedQuantity * UnitPrice;

    public decimal DiscountAmount =>
        Subtotal * DiscountPercentage / 100m;

    public decimal TaxableAmount => Subtotal - DiscountAmount;

    public decimal TaxAmount =>
        TaxableAmount * TaxPercentage / 100m;

    public decimal LineTotal => TaxableAmount + TaxAmount;

    private PurchaseOrderLine() { }

    public PurchaseOrderLine(
        int lineNumber,
        string itemDescription,
        decimal orderedQuantity,
        string unitOfMeasure,
        decimal unitPrice,
        decimal discountPercentage = 0,
        decimal taxPercentage = 0,
        string? itemCode = null,
        DateTime? expectedDeliveryDateUtc = null,
        string? notes = null,
        Guid? inventoryItemId = null)
    {
        if (lineNumber <= 0)
            throw new ArgumentException("Line number must be positive.");

        if (string.IsNullOrWhiteSpace(itemDescription))
            throw new ArgumentException("Item description is required.");

        if (orderedQuantity <= 0)
            throw new ArgumentException("Ordered quantity must be positive.");

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure is required.");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.");

        if (discountPercentage is < 0 or > 100)
            throw new ArgumentException(
                "Discount percentage must be between 0 and 100.");

        if (taxPercentage < 0)
            throw new ArgumentException("Tax percentage cannot be negative.");

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item ID cannot be empty.");

        Id = Guid.NewGuid();
        LineNumber = lineNumber;
        InventoryItemId = inventoryItemId;
        ItemDescription = itemDescription.Trim();
        ItemCode = itemCode?.Trim();
        OrderedQuantity = orderedQuantity;
        UnitOfMeasure = unitOfMeasure.Trim();
        UnitPrice = unitPrice;
        DiscountPercentage = discountPercentage;
        TaxPercentage = taxPercentage;
        ExpectedDeliveryDateUtc = expectedDeliveryDateUtc;
        Notes = notes?.Trim();
    }

    public void RecordReceivedQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Received quantity must be positive.");

        if (ReceivedQuantity + quantity > OrderedQuantity)
            throw new InvalidOperationException(
                "Received quantity cannot exceed the ordered quantity.");

        ReceivedQuantity += quantity;
    }
}

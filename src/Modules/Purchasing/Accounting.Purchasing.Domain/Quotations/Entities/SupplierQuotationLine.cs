namespace Accounting.Purchasing.Domain.Quotations.Entities;

public sealed class SupplierQuotationLine
{
    public Guid Id { get; private set; }
    public int LineNumber { get; private set; }

    public string ItemDescription { get; private set; } = null!;
    public string? ItemCode { get; private set; }

    public decimal QuotedQuantity { get; private set; }
    public string UnitOfMeasure { get; private set; } = null!;

    public decimal UnitPrice { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public decimal TaxPercentage { get; private set; }

    public DateTime? ExpectedDeliveryDateUtc { get; private set; }
    public string? Notes { get; private set; }

    public decimal GrossAmount => QuotedQuantity * UnitPrice;

    public decimal DiscountAmount =>
        Math.Round(GrossAmount * DiscountPercentage / 100m, 2);

    public decimal TaxableAmount => GrossAmount - DiscountAmount;

    public decimal TaxAmount =>
        Math.Round(TaxableAmount * TaxPercentage / 100m, 2);

    public decimal LineTotal => TaxableAmount + TaxAmount;

    private SupplierQuotationLine() { }

    public SupplierQuotationLine(
        int lineNumber,
        string itemDescription,
        string? itemCode,
        decimal quotedQuantity,
        string unitOfMeasure,
        decimal unitPrice,
        decimal discountPercentage = 0,
        decimal taxPercentage = 0,
        DateTime? expectedDeliveryDateUtc = null,
        string? notes = null)
    {
        if (lineNumber <= 0)
            throw new ArgumentException("Line number must be positive.");

        if (string.IsNullOrWhiteSpace(itemDescription))
            throw new ArgumentException("Item description is required.");

        if (quotedQuantity <= 0)
            throw new ArgumentException("Quoted quantity must be positive.");

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure is required.");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.");

        if (discountPercentage is < 0 or > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100.");

        if (taxPercentage is < 0 or > 100)
            throw new ArgumentException("Tax percentage must be between 0 and 100.");

        Id = Guid.NewGuid();
        LineNumber = lineNumber;
        ItemDescription = itemDescription.Trim();
        ItemCode = itemCode?.Trim();
        QuotedQuantity = quotedQuantity;
        UnitOfMeasure = unitOfMeasure.Trim();
        UnitPrice = unitPrice;
        DiscountPercentage = discountPercentage;
        TaxPercentage = taxPercentage;
        ExpectedDeliveryDateUtc = expectedDeliveryDateUtc;
        Notes = notes?.Trim();
    }
}
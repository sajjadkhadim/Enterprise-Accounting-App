
namespace Accounting.Purchasing.Domain.Quotations.Entities;

public sealed class SupplierQuotationComparisonLine
{
    public Guid Id { get; private set; }
    public Guid SupplierQuotationId { get; private set; }
    public Guid SupplierId { get; private set; }
    public string SupplierName { get; private set; } = null!;
    public string QuotationNumber { get; private set; } = null!;
    public string CurrencyCode { get; private set; } = null!;
    public decimal Subtotal { get; private set; }
    public decimal TotalDiscount { get; private set; }
    public decimal TotalTax { get; private set; }
    public decimal GrandTotal { get; private set; }
    public DateTime? ValidUntilUtc { get; private set; }
    public string? PaymentTerms { get; private set; }
    public string? DeliveryTerms { get; private set; }
    public int? DeliveryLeadTimeDays { get; private set; }
    public string? EvaluationNotes { get; private set; }
    public bool IsRecommended { get; private set; }

    private SupplierQuotationComparisonLine()
    {
    }

    public SupplierQuotationComparisonLine(
        Guid supplierQuotationId,
        Guid supplierId,
        string supplierName,
        string quotationNumber,
        string currencyCode,
        decimal subtotal,
        decimal totalDiscount,
        decimal totalTax,
        decimal grandTotal,
        DateTime? validUntilUtc,
        string? paymentTerms,
        string? deliveryTerms,
        int? deliveryLeadTimeDays = null,
        string? evaluationNotes = null)
    {
        if (supplierQuotationId == Guid.Empty)
            throw new ArgumentException("Supplier quotation is required.", nameof(supplierQuotationId));

        if (supplierId == Guid.Empty)
            throw new ArgumentException("Supplier is required.", nameof(supplierId));

        if (string.IsNullOrWhiteSpace(supplierName))
            throw new ArgumentException("Supplier name is required.", nameof(supplierName));

        if (string.IsNullOrWhiteSpace(quotationNumber))
            throw new ArgumentException("Quotation number is required.", nameof(quotationNumber));

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.", nameof(currencyCode));

        if (subtotal < 0 || totalDiscount < 0 || totalTax < 0 || grandTotal < 0)
            throw new ArgumentOutOfRangeException(nameof(grandTotal), "Quotation amounts cannot be negative.");

        if (deliveryLeadTimeDays < 0)
            throw new ArgumentOutOfRangeException(nameof(deliveryLeadTimeDays));

        Id = Guid.NewGuid();
        SupplierQuotationId = supplierQuotationId;
        SupplierId = supplierId;
        SupplierName = supplierName.Trim();
        QuotationNumber = quotationNumber.Trim();
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Subtotal = subtotal;
        TotalDiscount = totalDiscount;
        TotalTax = totalTax;
        GrandTotal = grandTotal;
        ValidUntilUtc = validUntilUtc;
        PaymentTerms = paymentTerms?.Trim();
        DeliveryTerms = deliveryTerms?.Trim();
        DeliveryLeadTimeDays = deliveryLeadTimeDays;
        EvaluationNotes = evaluationNotes?.Trim();
    }

    public void MarkRecommended()
    {
        IsRecommended = true;
    }

    public void ClearRecommendation()
    {
        IsRecommended = false;
    }

    public void UpdateEvaluationNotes(string? notes)
    {
        EvaluationNotes = notes?.Trim();
    }
}

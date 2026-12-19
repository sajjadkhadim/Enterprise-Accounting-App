
using Accounting.Domain.Common.Entities;

namespace Accounting.Purchasing.Domain.Invoices.Entities;

public sealed class SupplierInvoiceMatchingAuditLine : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid MatchingAuditId { get; private set; }
    public Guid SupplierInvoiceLineId { get; private set; }
    public Guid PurchaseOrderLineId { get; private set; }
    public Guid InventoryItemId { get; private set; }

    public decimal OrderedQuantity { get; private set; }
    public decimal ReceivedQuantity { get; private set; }
    public decimal PreviouslyInvoicedQuantity { get; private set; }
    public decimal CurrentInvoicedQuantity { get; private set; }
    public decimal RemainingReceivableQuantity { get; private set; }

    public decimal PurchaseOrderUnitPrice { get; private set; }
    public decimal InvoiceUnitPrice { get; private set; }
    public decimal QuantityVariance { get; private set; }
    public decimal UnitPriceVariance { get; private set; }

    public bool IsMatched { get; private set; }
    public string? Discrepancy { get; private set; }

    private SupplierInvoiceMatchingAuditLine()
    {
    }

    public SupplierInvoiceMatchingAuditLine(
        Guid tenantId,
        Guid companyId,
        Guid matchingAuditId,
        Guid supplierInvoiceLineId,
        Guid purchaseOrderLineId,
        Guid inventoryItemId,
        decimal orderedQuantity,
        decimal receivedQuantity,
        decimal previouslyInvoicedQuantity,
        decimal currentInvoicedQuantity,
        decimal remainingReceivableQuantity,
        decimal purchaseOrderUnitPrice,
        decimal invoiceUnitPrice,
        decimal quantityVariance,
        decimal unitPriceVariance,
        bool isMatched,
        string? discrepancy)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (matchingAuditId == Guid.Empty)
            throw new ArgumentException("Matching audit ID is required.");

        if (supplierInvoiceLineId == Guid.Empty)
            throw new ArgumentException("Supplier invoice line ID is required.");

        if (purchaseOrderLineId == Guid.Empty)
            throw new ArgumentException("Purchase order line ID is required.");

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item ID is required.");

        if (orderedQuantity < 0 ||
            receivedQuantity < 0 ||
            previouslyInvoicedQuantity < 0 ||
            currentInvoicedQuantity < 0 ||
            remainingReceivableQuantity < 0)
        {
            throw new ArgumentException("Matching quantities cannot be negative.");
        }

        CompanyId = companyId;
        MatchingAuditId = matchingAuditId;
        SupplierInvoiceLineId = supplierInvoiceLineId;
        PurchaseOrderLineId = purchaseOrderLineId;
        InventoryItemId = inventoryItemId;
        OrderedQuantity = orderedQuantity;
        ReceivedQuantity = receivedQuantity;
        PreviouslyInvoicedQuantity = previouslyInvoicedQuantity;
        CurrentInvoicedQuantity = currentInvoicedQuantity;
        RemainingReceivableQuantity = remainingReceivableQuantity;
        PurchaseOrderUnitPrice = purchaseOrderUnitPrice;
        InvoiceUnitPrice = invoiceUnitPrice;
        QuantityVariance = quantityVariance;
        UnitPriceVariance = unitPriceVariance;
        IsMatched = isMatched;
        Discrepancy = string.IsNullOrWhiteSpace(discrepancy)
            ? null
            : discrepancy.Trim();
    }
}

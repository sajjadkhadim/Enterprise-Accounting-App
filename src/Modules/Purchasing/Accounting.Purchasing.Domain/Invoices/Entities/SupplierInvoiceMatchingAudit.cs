
using Accounting.Domain.Common.Entities;

namespace Accounting.Purchasing.Domain.Invoices.Entities;

public sealed class SupplierInvoiceMatchingAudit : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid SupplierInvoiceId { get; private set; }
    public Guid PurchaseOrderId { get; private set; }
    public string InvoiceNumber { get; private set; } = string.Empty;
    public string PurchaseOrderNumber { get; private set; } = string.Empty;
    public string CurrencyCode { get; private set; } = string.Empty;
    public decimal InvoiceGrandTotal { get; private set; }
    public decimal PurchaseOrderTotal { get; private set; }
    public decimal TotalAmountVariance { get; private set; }
    public bool IsFullyMatched { get; private set; }
    public int MatchedLineCount { get; private set; }
    public int UnmatchedLineCount { get; private set; }
    public Guid MatchedByUserId { get; private set; }
    public DateTime MatchedAtUtc { get; private set; }

    private readonly List<SupplierInvoiceMatchingAuditLine> _lines = [];
    public IReadOnlyCollection<SupplierInvoiceMatchingAuditLine> Lines => _lines.AsReadOnly();

    private SupplierInvoiceMatchingAudit()
    {
    }

    public SupplierInvoiceMatchingAudit(
        Guid tenantId,
        Guid companyId,
        Guid supplierInvoiceId,
        Guid purchaseOrderId,
        string invoiceNumber,
        string purchaseOrderNumber,
        string currencyCode,
        decimal invoiceGrandTotal,
        decimal purchaseOrderTotal,
        bool isFullyMatched,
        int matchedLineCount,
        int unmatchedLineCount,
        Guid matchedByUserId)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (supplierInvoiceId == Guid.Empty)
            throw new ArgumentException("Supplier invoice ID is required.");

        if (purchaseOrderId == Guid.Empty)
            throw new ArgumentException("Purchase order ID is required.");

        if (matchedByUserId == Guid.Empty)
            throw new ArgumentException("Matched by user ID is required.");

        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("Invoice number is required.");

        if (string.IsNullOrWhiteSpace(purchaseOrderNumber))
            throw new ArgumentException("Purchase order number is required.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        if (matchedLineCount < 0 || unmatchedLineCount < 0)
            throw new ArgumentException("Line counts cannot be negative.");

        CompanyId = companyId;
        SupplierInvoiceId = supplierInvoiceId;
        PurchaseOrderId = purchaseOrderId;
        InvoiceNumber = invoiceNumber.Trim();
        PurchaseOrderNumber = purchaseOrderNumber.Trim();
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        InvoiceGrandTotal = invoiceGrandTotal;
        PurchaseOrderTotal = purchaseOrderTotal;
        TotalAmountVariance = invoiceGrandTotal - purchaseOrderTotal;
        IsFullyMatched = isFullyMatched;
        MatchedLineCount = matchedLineCount;
        UnmatchedLineCount = unmatchedLineCount;
        MatchedByUserId = matchedByUserId;
        MatchedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(SupplierInvoiceMatchingAuditLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (_lines.Any(x => x.SupplierInvoiceLineId == line.SupplierInvoiceLineId))
            throw new InvalidOperationException(
                "A matching audit line already exists for this invoice line.");

        _lines.Add(line);
    }
}

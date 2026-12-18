using Accounting.Domain.Common.Entities;
using Accounting.Purchasing.Domain.PurchaseOrders.Enums;

namespace Accounting.Purchasing.Domain.PurchaseOrders.Entities;

public sealed class PurchaseOrder : TenantEntity
{
    private readonly List<PurchaseOrderLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public Guid SupplierId { get; private set; }
    public Guid? RequestForQuotationId { get; private set; }
    public Guid? SupplierQuotationId { get; private set; }
    public Guid? ApprovalWorkflowId { get; private set; }
    public string PurchaseOrderNumber { get; private set; } = string.Empty;
    public DateTime PurchaseOrderDateUtc { get; private set; }
    public DateTime? ExpectedDeliveryDateUtc { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;
    public string? PaymentTerms { get; private set; }
    public string? DeliveryTerms { get; private set; }
    public string? ShippingAddress { get; private set; }
    public string? Notes { get; private set; }
    public PurchaseOrderStatus Status { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public DateTime? SentToSupplierAtUtc { get; private set; }
    public decimal Subtotal => _lines.Sum(x => x.Subtotal);
    public decimal TotalDiscount => _lines.Sum(x => x.DiscountAmount);
    public decimal TotalTax => _lines.Sum(x => x.TaxAmount);
    public decimal GrandTotal => _lines.Sum(x => x.LineTotal);

    public IReadOnlyCollection<PurchaseOrderLine> Lines => _lines.AsReadOnly();

    private PurchaseOrder() { }

    public PurchaseOrder(
        Guid tenantId,
        Guid companyId,
        Guid supplierId,
        string purchaseOrderNumber,
        DateTime purchaseOrderDateUtc,
        string currencyCode,
        Guid createdByUserId,
        Guid? requestForQuotationId = null,
        Guid? supplierQuotationId = null,
        DateTime? expectedDeliveryDateUtc = null,
        string? paymentTerms = null,
        string? deliveryTerms = null,
        string? shippingAddress = null,
        string? notes = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.", nameof(companyId));

        if (supplierId == Guid.Empty)
            throw new ArgumentException("Supplier is required.", nameof(supplierId));

        if (string.IsNullOrWhiteSpace(purchaseOrderNumber))
            throw new ArgumentException("Purchase order number is required.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("Created by user is required.");

        if (expectedDeliveryDateUtc.HasValue &&
            expectedDeliveryDateUtc.Value < purchaseOrderDateUtc)
            throw new ArgumentException(
                "Expected delivery date cannot be before the purchase order date.");

        CompanyId = companyId;
        SupplierId = supplierId;
        RequestForQuotationId = requestForQuotationId;
        SupplierQuotationId = supplierQuotationId;
        PurchaseOrderNumber = purchaseOrderNumber.Trim();
        PurchaseOrderDateUtc = purchaseOrderDateUtc;
        ExpectedDeliveryDateUtc = expectedDeliveryDateUtc;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        CreatedByUserId = createdByUserId;
        PaymentTerms = paymentTerms?.Trim();
        DeliveryTerms = deliveryTerms?.Trim();
        ShippingAddress = shippingAddress?.Trim();
        Notes = notes?.Trim();
        Status = PurchaseOrderStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(PurchaseOrderLine line)
    {
        if (Status != PurchaseOrderStatus.Draft)
            throw new InvalidOperationException(
                "Lines can only be added to a draft purchase order.");

        if (_lines.Any(x => x.LineNumber == line.LineNumber))
            throw new InvalidOperationException(
                "A line with this line number already exists.");

        _lines.Add(line);
    }

    public void LinkApprovalWorkflow(Guid approvalWorkflowId)
    {
        if (Status != PurchaseOrderStatus.Draft)
            throw new InvalidOperationException(
                "An approval workflow can only be linked to a draft purchase order.");

        if (approvalWorkflowId == Guid.Empty)
            throw new ArgumentException("Approval workflow ID is required.");

        if (ApprovalWorkflowId.HasValue)
            throw new InvalidOperationException(
                "An approval workflow is already linked to this purchase order.");

        ApprovalWorkflowId = approvalWorkflowId;
    }

    public void Submit()
    {
        if (Status != PurchaseOrderStatus.Draft)
            throw new InvalidOperationException(
                "Only draft purchase orders can be submitted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "A purchase order must contain at least one line.");

        SubmittedAtUtc = DateTime.UtcNow;
        Status = PurchaseOrderStatus.PendingApproval;
    }

    public void Approve(Guid approvedByUserId)
    {
        if (Status != PurchaseOrderStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only purchase orders pending approval can be approved.");

        if (approvedByUserId == Guid.Empty)
            throw new ArgumentException("Approving user is required.");

        ApprovedByUserId = approvedByUserId;
        ApprovedAtUtc = DateTime.UtcNow;
        Status = PurchaseOrderStatus.Approved;
    }

    public void Reject()
    {
        if (Status != PurchaseOrderStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only purchase orders pending approval can be rejected.");

        Status = PurchaseOrderStatus.Rejected;
    }

    public void MarkSentToSupplier()
    {
        if (Status != PurchaseOrderStatus.Approved)
            throw new InvalidOperationException(
                "Only approved purchase orders can be sent to suppliers.");

        SentToSupplierAtUtc = DateTime.UtcNow;
        Status = PurchaseOrderStatus.SentToSupplier;
    }

    public void Cancel()
    {
        if (Status is PurchaseOrderStatus.FullyReceived
            or PurchaseOrderStatus.Closed
            or PurchaseOrderStatus.Cancelled)
            throw new InvalidOperationException(
                "This purchase order cannot be cancelled.");

        Status = PurchaseOrderStatus.Cancelled;
    }

    public void RecordGoodsReceipt(
        IReadOnlyDictionary<Guid, decimal> receivedQuantities)
    {
        ArgumentNullException.ThrowIfNull(receivedQuantities);

        if (Status is not (
            PurchaseOrderStatus.SentToSupplier or
            PurchaseOrderStatus.PartiallyReceived))
        {
            throw new InvalidOperationException(
                "Goods can only be received for purchase orders sent to suppliers or partially received.");
        }

        var inventoryLines = _lines
            .Where(line => line.InventoryItemId.HasValue)
            .ToList();

        if (inventoryLines.Count == 0)
            throw new InvalidOperationException(
                "This purchase order has no inventory-linked lines.");

        foreach (var entry in receivedQuantities)
        {
            var line = inventoryLines.SingleOrDefault(
                x => x.Id == entry.Key);

            if (line is null)
                throw new InvalidOperationException(
                    $"Purchase order line '{entry.Key}' was not found or is not inventory-linked.");

            line.RecordReceivedQuantity(entry.Value);
        }

        var allReceived = inventoryLines.All(
            line => line.ReceivedQuantity >= line.OrderedQuantity);

        Status = allReceived
            ? PurchaseOrderStatus.FullyReceived
            : PurchaseOrderStatus.PartiallyReceived;
    }
}
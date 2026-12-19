
using Accounting.Domain.Common.Entities;
using Accounting.Purchasing.Domain.Invoices.Enums;

namespace Accounting.Purchasing.Domain.Invoices.Entities;

public sealed class SupplierInvoice : TenantEntity
{
    private readonly List<SupplierInvoiceLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public Guid? AccountingBookId { get; private set; }
    public Guid? SupplierBillId { get; private set; }
    public Guid? JournalEntryId { get; private set; }
    public Guid SupplierId { get; private set; }
    public Guid? PurchaseOrderId { get; private set; }

    public string InvoiceNumber { get; private set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; private set; }
    public DateTime? DueDateUtc { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;
    public string? SupplierReference { get; private set; }
    public string? Notes { get; private set; }

    public SupplierInvoiceStatus Status { get; private set; }

    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public Guid? ApprovalWorkflowId { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }

    public decimal Subtotal => _lines.Sum(x => x.Subtotal);
    public decimal TotalDiscount => _lines.Sum(x => x.DiscountAmount);
    public decimal TotalTax => _lines.Sum(x => x.TaxAmount);
    public decimal GrandTotal => _lines.Sum(x => x.LineTotal);

    public IReadOnlyCollection<SupplierInvoiceLine> Lines =>
        _lines.AsReadOnly();

    private SupplierInvoice()
    {
    }

    public SupplierInvoice(
        Guid tenantId,
        Guid companyId,
        Guid supplierId,
        string invoiceNumber,
        DateTime invoiceDateUtc,
        string currencyCode,
        Guid createdByUserId,
        Guid? purchaseOrderId = null,
        DateTime? dueDateUtc = null,
        string? supplierReference = null,
        string? notes = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (supplierId == Guid.Empty)
            throw new ArgumentException("Supplier ID is required.");

        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("Invoice number is required.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("Created by user is required.");

        if (purchaseOrderId == Guid.Empty)
            throw new ArgumentException("Purchase order ID cannot be empty.");

        if (dueDateUtc.HasValue && dueDateUtc.Value < invoiceDateUtc)
            throw new ArgumentException(
                "Due date cannot be before invoice date.");

        CompanyId = companyId;
        SupplierId = supplierId;
        PurchaseOrderId = purchaseOrderId;

        InvoiceNumber = invoiceNumber.Trim();
        InvoiceDateUtc = invoiceDateUtc;
        DueDateUtc = dueDateUtc;

        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        SupplierReference = NormalizeOptional(supplierReference);
        Notes = NormalizeOptional(notes);

        CreatedByUserId = createdByUserId;
        CreatedAtUtc = DateTime.UtcNow;
        Status = SupplierInvoiceStatus.Draft;
    }

    public void AddLine(SupplierInvoiceLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != SupplierInvoiceStatus.Draft)
            throw new InvalidOperationException(
                "Lines can only be added to a draft supplier invoice.");

        if (_lines.Any(x => x.LineNumber == line.LineNumber))
            throw new InvalidOperationException(
                "A line with this line number already exists.");

        _lines.Add(line);
    }

    public void Submit()
    {
        if (Status != SupplierInvoiceStatus.Draft)
            throw new InvalidOperationException(
                "Only draft supplier invoices can be submitted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "A supplier invoice must contain at least one line.");

        if (GrandTotal <= 0)
            throw new InvalidOperationException(
                "Supplier invoice total must be greater than zero.");

        SubmittedAtUtc = DateTime.UtcNow;
        Status = SupplierInvoiceStatus.Submitted;
    }

    public void MarkUnderReview()
    {
        if (Status != SupplierInvoiceStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted supplier invoices can be reviewed.");

        Status = SupplierInvoiceStatus.UnderReview;
    }

    public void MarkMatched()
    {
        if (Status != SupplierInvoiceStatus.UnderReview)
            throw new InvalidOperationException(
                "Only invoices under review can be marked as matched.");

        Status = SupplierInvoiceStatus.Matched;
    }

    public void MarkPartiallyMatched()
    {
        if (Status != SupplierInvoiceStatus.UnderReview)
            throw new InvalidOperationException(
                "Only invoices under review can be partially matched.");

        Status = SupplierInvoiceStatus.PartiallyMatched;
    }

    public void Reject()
    {
        if (Status is not (
            SupplierInvoiceStatus.Submitted or
            SupplierInvoiceStatus.UnderReview))
        {
            throw new InvalidOperationException(
                "Only submitted or reviewed invoices can be rejected.");
        }

        Status = SupplierInvoiceStatus.Rejected;
    }

    public void Approve(Guid approvedByUserId)
    {
        if (Status != SupplierInvoiceStatus.Matched)
            throw new InvalidOperationException(
                "Only fully matched supplier invoices can be approved.");

        if (approvedByUserId == Guid.Empty)
            throw new ArgumentException("Approving user is required.");

        ApprovedByUserId = approvedByUserId;
        ApprovedAtUtc = DateTime.UtcNow;
        Status = SupplierInvoiceStatus.Approved;
    }

    public void MarkPosted()
    {
        if (Status != SupplierInvoiceStatus.Approved)
            throw new InvalidOperationException(
                "Only approved supplier invoices can be posted.");

        if (!SupplierBillId.HasValue)
            throw new InvalidOperationException(
                "An accounts payable bill must be linked before posting.");

        if (!JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry must be linked before posting.");

        if (!AccountingBookId.HasValue)
            throw new InvalidOperationException(
                "An accounting book must be linked before posting.");

        PostedAtUtc = DateTime.UtcNow;
        Status = SupplierInvoiceStatus.Posted;
    }

    public void Cancel()
    {
        if (Status is SupplierInvoiceStatus.Posted
            or SupplierInvoiceStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "This supplier invoice cannot be cancelled.");
        }

        Status = SupplierInvoiceStatus.Cancelled;
    }

    public void LinkApprovalWorkflow(Guid approvalWorkflowId)
    {
        if (approvalWorkflowId == Guid.Empty)
            throw new ArgumentException("Approval workflow ID is required.");

        if (Status != SupplierInvoiceStatus.Matched &&
            Status != SupplierInvoiceStatus.PartiallyMatched)
            throw new InvalidOperationException(
                "Only matched or partially matched invoices can be submitted for approval.");

        if (ApprovalWorkflowId.HasValue)
            throw new InvalidOperationException(
                "An approval workflow is already linked to this invoice.");

        ApprovalWorkflowId = approvalWorkflowId;
    }

    public void LinkAccountingBook(Guid accountingBookId)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (Status != SupplierInvoiceStatus.Approved)
            throw new InvalidOperationException(
                "Only approved supplier invoices can be linked to an accounting book.");

        if (AccountingBookId.HasValue)
            throw new InvalidOperationException(
                "An accounting book is already linked to this invoice.");

        AccountingBookId = accountingBookId;
    }

    public void LinkSupplierBill(Guid supplierBillId)
    {
        if (supplierBillId == Guid.Empty)
            throw new ArgumentException("Supplier bill ID is required.");

        if (Status != SupplierInvoiceStatus.Approved)
            throw new InvalidOperationException(
                "Only approved supplier invoices can be linked to an accounts payable bill.");

        if (SupplierBillId.HasValue)
            throw new InvalidOperationException(
                "An accounts payable bill is already linked to this invoice.");

        SupplierBillId = supplierBillId;
    }

    public void LinkJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (Status != SupplierInvoiceStatus.Approved)
            throw new InvalidOperationException(
                "Only approved supplier invoices can be linked to a journal entry.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already linked to this invoice.");

        JournalEntryId = journalEntryId;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

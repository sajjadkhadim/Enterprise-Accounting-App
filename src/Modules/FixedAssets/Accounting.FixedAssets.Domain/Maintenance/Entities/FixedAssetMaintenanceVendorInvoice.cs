
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceVendorInvoice : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid VendorId { get; private set; }
    public Guid WorkOrderId { get; private set; }

    public string InvoiceNumber { get; private set; } = string.Empty;
    public DateOnly InvoiceDate { get; private set; }
    public DateOnly? DueDate { get; private set; }

    public decimal Amount { get; private set; }
    public decimal PaidAmount { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public string? Notes { get; private set; }

    public bool IsPaid => PaidAmount >= Amount;
    public decimal OutstandingAmount => Amount - PaidAmount;

    public MaintenanceVendorInvoiceApprovalStatus ApprovalStatus { get; private set; }
        = MaintenanceVendorInvoiceApprovalStatus.Draft;

    public Guid? SubmittedByUserId { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }

    public Guid? ApprovedByUserId { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    public Guid? RejectedByUserId { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }

    public string? RejectionReason { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private FixedAssetMaintenanceVendorInvoice() { }

    public FixedAssetMaintenanceVendorInvoice(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid vendorId,
        Guid workOrderId,
        string invoiceNumber,
        DateOnly invoiceDate,
        DateOnly? dueDate,
        decimal amount,
        string currencyCode,
        string? notes)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (vendorId == Guid.Empty)
            throw new ArgumentException("Vendor is required.");

        if (workOrderId == Guid.Empty)
            throw new ArgumentException("Work order is required.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        VendorId = vendorId;
        WorkOrderId = workOrderId;

        SetDetails(
            invoiceNumber,
            invoiceDate,
            dueDate,
            amount,
            currencyCode,
            notes);

        PaidAmount = 0m;
        ApprovalStatus = MaintenanceVendorInvoiceApprovalStatus.Draft;

        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void Update(
        string invoiceNumber,
        DateOnly invoiceDate,
        DateOnly? dueDate,
        decimal amount,
        string currencyCode,
        string? notes)
    {
        if (ApprovalStatus != MaintenanceVendorInvoiceApprovalStatus.Draft &&
            ApprovalStatus != MaintenanceVendorInvoiceApprovalStatus.Rejected)
        {
            throw new InvalidOperationException(
                "Only draft or rejected invoices can be updated.");
        }

        if (PaidAmount > amount)
            throw new InvalidOperationException(
                "Invoice amount cannot be less than the amount already paid.");

        SetDetails(
            invoiceNumber,
            invoiceDate,
            dueDate,
            amount,
            currencyCode,
            notes);

        if (ApprovalStatus == MaintenanceVendorInvoiceApprovalStatus.Rejected)
        {
            ApprovalStatus = MaintenanceVendorInvoiceApprovalStatus.Draft;
            RejectedByUserId = null;
            RejectedAtUtc = null;
            RejectionReason = null;
        }

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Submit(Guid submittedByUserId)
    {
        if (submittedByUserId == Guid.Empty)
            throw new ArgumentException("Submitting user is required.");

        if (ApprovalStatus != MaintenanceVendorInvoiceApprovalStatus.Draft)
            throw new InvalidOperationException(
                "Only draft invoices can be submitted.");

        if (PaidAmount > 0)
            throw new InvalidOperationException(
                "An invoice with recorded payments cannot be submitted.");

        ApprovalStatus = MaintenanceVendorInvoiceApprovalStatus.Submitted;
        SubmittedByUserId = submittedByUserId;
        SubmittedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Approve(Guid approvedByUserId)
    {
        if (approvedByUserId == Guid.Empty)
            throw new ArgumentException("Approving user is required.");

        if (ApprovalStatus != MaintenanceVendorInvoiceApprovalStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted invoices can be approved.");

        if (SubmittedByUserId == approvedByUserId)
            throw new InvalidOperationException(
                "The submitter cannot approve their own invoice.");

        ApprovalStatus = MaintenanceVendorInvoiceApprovalStatus.Approved;
        ApprovedByUserId = approvedByUserId;
        ApprovedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Reject(Guid rejectedByUserId, string reason)
    {
        if (rejectedByUserId == Guid.Empty)
            throw new ArgumentException("Rejecting user is required.");

        if (ApprovalStatus != MaintenanceVendorInvoiceApprovalStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted invoices can be rejected.");

        if (SubmittedByUserId == rejectedByUserId)
            throw new InvalidOperationException(
                "The submitter cannot reject their own invoice.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required.");

        if (reason.Trim().Length > 2000)
            throw new ArgumentException(
                "Rejection reason cannot exceed 2000 characters.");

        ApprovalStatus = MaintenanceVendorInvoiceApprovalStatus.Rejected;
        RejectedByUserId = rejectedByUserId;
        RejectedAtUtc = DateTime.UtcNow;
        RejectionReason = reason.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RecordPayment(decimal paymentAmount)
    {
        if (ApprovalStatus != MaintenanceVendorInvoiceApprovalStatus.Approved)
            throw new InvalidOperationException(
                "Only approved invoices can receive payments.");

        if (paymentAmount <= 0)
            throw new ArgumentOutOfRangeException(nameof(paymentAmount));

        if (IsPaid)
            throw new InvalidOperationException(
                "Invoice is already fully paid.");

        if (PaidAmount + paymentAmount > Amount)
            throw new InvalidOperationException(
                "Payment cannot exceed the outstanding invoice amount.");

        PaidAmount += paymentAmount;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void SetDetails(
        string invoiceNumber,
        DateOnly invoiceDate,
        DateOnly? dueDate,
        decimal amount,
        string currencyCode,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("Invoice number is required.");

        if (invoiceNumber.Trim().Length > 100)
            throw new ArgumentException(
                "Invoice number cannot exceed 100 characters.");

        if (dueDate.HasValue && dueDate.Value < invoiceDate)
            throw new ArgumentException(
                "Due date cannot be before invoice date.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "A three-character currency code is required.");
        }

        if (notes?.Length > 2000)
            throw new ArgumentException("Notes cannot exceed 2000 characters.");

        InvoiceNumber = invoiceNumber.Trim().ToUpperInvariant();
        InvoiceDate = invoiceDate;
        DueDate = dueDate;
        Amount = amount;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
}

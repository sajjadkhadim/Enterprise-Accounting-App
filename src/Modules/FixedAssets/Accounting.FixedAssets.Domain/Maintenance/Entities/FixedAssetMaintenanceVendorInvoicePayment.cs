using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceVendorInvoicePayment : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid InvoiceId { get; private set; }

    public decimal Amount { get; private set; }
    public DateOnly PaymentDate { get; private set; }
    public string PaymentReference { get; private set; } = string.Empty;
    public string? Notes { get; private set; }

    public Guid RecordedByUserId { get; private set; }
    public DateTime RecordedAtUtc { get; private set; }

    private FixedAssetMaintenanceVendorInvoicePayment() { }

    public FixedAssetMaintenanceVendorInvoicePayment(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        decimal amount,
        DateOnly paymentDate,
        string paymentReference,
        Guid recordedByUserId,
        string? notes)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (invoiceId == Guid.Empty)
            throw new ArgumentException("Invoice is required.");

        if (recordedByUserId == Guid.Empty)
            throw new ArgumentException("Recording user is required.");

        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(paymentReference))
            throw new ArgumentException("Payment reference is required.");

        if (paymentReference.Trim().Length > 100)
            throw new ArgumentException("Payment reference cannot exceed 100 characters.");

        if (notes?.Length > 2000)
            throw new ArgumentException("Notes cannot exceed 2000 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        InvoiceId = invoiceId;
        Amount = amount;
        PaymentDate = paymentDate;
        PaymentReference = paymentReference.Trim();
        RecordedByUserId = recordedByUserId;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        RecordedAtUtc = DateTime.UtcNow;
    }
}
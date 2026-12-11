using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceVendorInvoiceEmailHistory : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid InvoiceId { get; private set; }

    public string RecipientEmail { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;

    public Guid SentByUserId { get; private set; }
    public DateTime SentAtUtc { get; private set; }

    public bool IsSuccessful { get; private set; }
    public string? ErrorMessage { get; private set; }

    private FixedAssetMaintenanceVendorInvoiceEmailHistory()
    {
    }

    public FixedAssetMaintenanceVendorInvoiceEmailHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        string recipientEmail,
        string subject,
        Guid sentByUserId,
        bool isSuccessful,
        string? errorMessage = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (invoiceId == Guid.Empty)
            throw new ArgumentException("Invoice ID is required.");

        if (sentByUserId == Guid.Empty)
            throw new ArgumentException("Sender user ID is required.");

        if (string.IsNullOrWhiteSpace(recipientEmail))
            throw new ArgumentException("Recipient email is required.");

        if (recipientEmail.Length > 320)
            throw new ArgumentException("Recipient email cannot exceed 320 characters.");

        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Email subject is required.");

        if (subject.Length > 500)
            throw new ArgumentException("Email subject cannot exceed 500 characters.");

        if (errorMessage?.Length > 2000)
            throw new ArgumentException("Error message cannot exceed 2000 characters.");

        if (isSuccessful && !string.IsNullOrWhiteSpace(errorMessage))
            throw new ArgumentException("Successful email history cannot contain an error.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        InvoiceId = invoiceId;
        RecipientEmail = recipientEmail.Trim();
        Subject = subject.Trim();
        SentByUserId = sentByUserId;
        SentAtUtc = DateTime.UtcNow;
        IsSuccessful = isSuccessful;
        ErrorMessage = errorMessage;
    }
}
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceVendorInvoiceApprovalHistory
    : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid InvoiceId { get; private set; }

    public MaintenanceVendorInvoiceApprovalStatus Status { get; private set; }

    public Guid ActionByUserId { get; private set; }
    public DateTime ActionAtUtc { get; private set; }

    public string? Comments { get; private set; }

    private FixedAssetMaintenanceVendorInvoiceApprovalHistory() { }

    public FixedAssetMaintenanceVendorInvoiceApprovalHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        MaintenanceVendorInvoiceApprovalStatus status,
        Guid actionByUserId,
        string? comments)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (invoiceId == Guid.Empty)
            throw new ArgumentException("Invoice is required.");

        if (actionByUserId == Guid.Empty)
            throw new ArgumentException("Action user is required.");

        if (!Enum.IsDefined(status))
            throw new ArgumentException("Invalid approval status.");

        if (comments?.Length > 2000)
            throw new ArgumentException("Comments cannot exceed 2000 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        InvoiceId = invoiceId;
        Status = status;
        ActionByUserId = actionByUserId;
        ActionAtUtc = DateTime.UtcNow;
        Comments = string.IsNullOrWhiteSpace(comments) ? null : comments.Trim();
    }
}
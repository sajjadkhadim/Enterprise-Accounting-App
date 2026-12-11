namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed class EmailMaintenanceVendorInvoiceRequest
{
    public Guid AccountingBookId { get; set; }

    public string RecipientEmail { get; set; } = string.Empty;

    public string? Message { get; set; }
}
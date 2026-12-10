namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record RejectMaintenanceVendorInvoiceRequest(
    Guid AccountingBookId,
    string Reason);
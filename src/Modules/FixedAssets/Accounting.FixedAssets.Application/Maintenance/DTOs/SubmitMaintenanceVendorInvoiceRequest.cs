namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record SubmitMaintenanceVendorInvoiceRequest(
    Guid AccountingBookId);
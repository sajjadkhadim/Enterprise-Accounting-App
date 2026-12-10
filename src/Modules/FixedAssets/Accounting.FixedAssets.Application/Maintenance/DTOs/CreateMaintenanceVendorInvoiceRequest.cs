namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record CreateMaintenanceVendorInvoiceRequest(
    Guid AccountingBookId,
    Guid VendorId,
    Guid WorkOrderId,
    string InvoiceNumber,
    DateOnly InvoiceDate,
    DateOnly? DueDate,
    decimal Amount,
    string CurrencyCode,
    string? Notes);
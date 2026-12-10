namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record UpdateMaintenanceVendorInvoiceRequest(
    Guid AccountingBookId,
    string InvoiceNumber,
    DateOnly InvoiceDate,
    DateOnly? DueDate,
    decimal Amount,
    string CurrencyCode,
    string? Notes);
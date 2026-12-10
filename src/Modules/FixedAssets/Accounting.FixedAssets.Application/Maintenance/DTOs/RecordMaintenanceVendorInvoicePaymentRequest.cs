namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record RecordMaintenanceVendorInvoicePaymentRequest(
    Guid AccountingBookId,
    decimal PaymentAmount,
    DateOnly PaymentDate,
    string PaymentReference,
    string? Notes);
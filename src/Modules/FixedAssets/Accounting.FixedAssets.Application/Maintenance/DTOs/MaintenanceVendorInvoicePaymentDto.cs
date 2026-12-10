namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceVendorInvoicePaymentDto(
    Guid Id,
    Guid InvoiceId,
    decimal Amount,
    DateOnly PaymentDate,
    string PaymentReference,
    string? Notes,
    Guid RecordedByUserId,
    DateTime RecordedAtUtc);
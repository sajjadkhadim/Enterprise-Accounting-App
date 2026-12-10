namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceVendorPaymentReportDto(
    Guid VendorId,
    string VendorName,
    string CurrencyCode,
    decimal TotalPaid,
    int PaymentCount,
    DateOnly FirstPaymentDate,
    DateOnly LastPaymentDate);
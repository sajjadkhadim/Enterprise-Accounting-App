namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceVendorInvoiceAgingDto(
    Guid VendorId,
    string VendorName,
    string CurrencyCode,
    decimal CurrentAmount,
    decimal Days1To30Amount,
    decimal Days31To60Amount,
    decimal Days61To90Amount,
    decimal Over90DaysAmount,
    decimal TotalOutstandingAmount,
    int InvoiceCount);
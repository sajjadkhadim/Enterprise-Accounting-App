namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record UpdateMaintenanceVendorRequest(
    string VendorName,
    string? ContactPerson,
    string? Email,
    string? Phone,
    string? Address,
    string? TaxRegistrationNumber,
    string? Notes);
namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceVendorDto(
    Guid Id,
    string VendorName,
    string? ContactPerson,
    string? Email,
    string? Phone,
    string? Address,
    string? TaxRegistrationNumber,
    string? Notes,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
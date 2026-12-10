using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceVendor : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public string VendorName { get; private set; } = string.Empty;
    public string? ContactPerson { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Address { get; private set; }
    public string? TaxRegistrationNumber { get; private set; }
    public string? Notes { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private FixedAssetMaintenanceVendor()
    {
    }

    public FixedAssetMaintenanceVendor(
        Guid tenantId,
        Guid companyId,
        string vendorName,
        string? contactPerson,
        string? email,
        string? phone,
        string? address,
        string? taxRegistrationNumber,
        string? notes)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        CompanyId = companyId;
        SetDetails(
            vendorName,
            contactPerson,
            email,
            phone,
            address,
            taxRegistrationNumber,
            notes);

        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void Update(
        string vendorName,
        string? contactPerson,
        string? email,
        string? phone,
        string? address,
        string? taxRegistrationNumber,
        string? notes)
    {
        SetDetails(
            vendorName,
            contactPerson,
            email,
            phone,
            address,
            taxRegistrationNumber,
            notes);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void SetDetails(
        string vendorName,
        string? contactPerson,
        string? email,
        string? phone,
        string? address,
        string? taxRegistrationNumber,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(vendorName))
            throw new ArgumentException("Vendor name is required.");

        if (vendorName.Trim().Length > 200)
            throw new ArgumentException("Vendor name cannot exceed 200 characters.");

        if (contactPerson?.Length > 200)
            throw new ArgumentException("Contact person cannot exceed 200 characters.");

        if (email?.Length > 200)
            throw new ArgumentException("Email cannot exceed 200 characters.");

        if (phone?.Length > 50)
            throw new ArgumentException("Phone cannot exceed 50 characters.");

        if (address?.Length > 1000)
            throw new ArgumentException("Address cannot exceed 1000 characters.");

        if (taxRegistrationNumber?.Length > 100)
            throw new ArgumentException("Tax registration number cannot exceed 100 characters.");

        if (notes?.Length > 2000)
            throw new ArgumentException("Notes cannot exceed 2000 characters.");

        VendorName = vendorName.Trim();
        ContactPerson = contactPerson?.Trim();
        Email = email?.Trim();
        Phone = phone?.Trim();
        Address = address?.Trim();
        TaxRegistrationNumber = taxRegistrationNumber?.Trim();
        Notes = notes?.Trim();
    }
}
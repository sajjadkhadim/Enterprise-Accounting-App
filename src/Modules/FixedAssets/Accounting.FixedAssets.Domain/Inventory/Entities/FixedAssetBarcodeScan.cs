
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Inventory.Entities;

public sealed class FixedAssetBarcodeScan : TenantEntity
{
    private FixedAssetBarcodeScan()
    {
    }

    public Guid CompanyId { get; private set; }
    public Guid FixedAssetId { get; private set; }
    public Guid BarcodeId { get; private set; }
    public Guid ScannedByUserId { get; private set; }
    public DateTime ScannedAtUtc { get; private set; }
    public string? DeviceIdentifier { get; private set; }
    public string? Notes { get; private set; }

    public FixedAssetBarcodeScan(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        Guid barcodeId,
        Guid scannedByUserId,
        string? deviceIdentifier = null,
        string? notes = null) : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        if (barcodeId == Guid.Empty)
            throw new ArgumentException("Barcode ID is required.");

        if (scannedByUserId == Guid.Empty)
            throw new ArgumentException("Scanning user ID is required.");

        if (deviceIdentifier?.Length > 200)
            throw new ArgumentException("Device identifier cannot exceed 200 characters.");

        if (notes?.Length > 1000)
            throw new ArgumentException("Notes cannot exceed 1000 characters.");

        CompanyId = companyId;
        FixedAssetId = fixedAssetId;
        BarcodeId = barcodeId;
        ScannedByUserId = scannedByUserId;
        DeviceIdentifier = deviceIdentifier?.Trim();
        Notes = notes?.Trim();
        ScannedAtUtc = DateTime.UtcNow;
    }
}

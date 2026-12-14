
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Inventory.Entities;

public sealed class FixedAssetBarcode : TenantEntity
{
    private FixedAssetBarcode()
    {
    }

    public Guid CompanyId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public string BarcodeValue { get; private set; } = string.Empty;
    public string BarcodeType { get; private set; } = "QR";
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public FixedAssetBarcode(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        string barcodeValue,
        string barcodeType = "QR"): base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.", nameof(fixedAssetId));

        if (string.IsNullOrWhiteSpace(barcodeValue))
            throw new ArgumentException("Barcode value is required.", nameof(barcodeValue));

        if (barcodeValue.Length > 200)
            throw new ArgumentException("Barcode value cannot exceed 200 characters.", nameof(barcodeValue));

        if (barcodeType is not ("QR" or "CODE128" or "EAN13"))
            throw new ArgumentException("Unsupported barcode type.", nameof(barcodeType));

        CompanyId = companyId;
        FixedAssetId = fixedAssetId;
        BarcodeValue = barcodeValue.Trim();
        BarcodeType = barcodeType;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
    }

    public void Reactivate()
    {
        IsActive = true;
    }
}

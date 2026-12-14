
using Accounting.FixedAssets.Domain.Inventory.Entities;

namespace Accounting.FixedAssets.Application.Inventory.DTOs;

public sealed record FixedAssetBarcodeResponse(
    Guid Id,
    Guid FixedAssetId,
    string BarcodeValue,
    string BarcodeType,
    bool IsActive,
    DateTime CreatedAtUtc)
{
    public static FixedAssetBarcodeResponse FromEntity(FixedAssetBarcode barcode)
    {
        return new FixedAssetBarcodeResponse(
            barcode.Id,
            barcode.FixedAssetId,
            barcode.BarcodeValue,
            barcode.BarcodeType,
            barcode.IsActive,
            barcode.CreatedAtUtc);
    }
}

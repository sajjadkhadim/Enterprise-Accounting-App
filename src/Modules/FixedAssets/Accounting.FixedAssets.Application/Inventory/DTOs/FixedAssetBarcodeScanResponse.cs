
using Accounting.FixedAssets.Domain.Inventory.Entities;

namespace Accounting.FixedAssets.Application.Inventory.DTOs;

public sealed record FixedAssetBarcodeScanResponse(
    Guid Id,
    Guid FixedAssetId,
    Guid BarcodeId,
    Guid ScannedByUserId,
    DateTime ScannedAtUtc,
    string? DeviceIdentifier,
    string? Notes)
{
    public static FixedAssetBarcodeScanResponse FromEntity(
        FixedAssetBarcodeScan scan)
    {
        return new FixedAssetBarcodeScanResponse(
            scan.Id,
            scan.FixedAssetId,
            scan.BarcodeId,
            scan.ScannedByUserId,
            scan.ScannedAtUtc,
            scan.DeviceIdentifier,
            scan.Notes);
    }
}


namespace Accounting.FixedAssets.Application.Inventory.DTOs;

public sealed record ScanFixedAssetBarcodeRequest(
    string BarcodeValue,
    string? DeviceIdentifier = null,
    string? Notes = null);

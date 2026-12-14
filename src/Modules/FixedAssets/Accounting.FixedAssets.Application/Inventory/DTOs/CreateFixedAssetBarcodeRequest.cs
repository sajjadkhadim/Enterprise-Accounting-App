
namespace Accounting.FixedAssets.Application.Inventory.DTOs;

public sealed record CreateFixedAssetBarcodeRequest(
    Guid FixedAssetId,
    string BarcodeValue,
    string BarcodeType = "QR");

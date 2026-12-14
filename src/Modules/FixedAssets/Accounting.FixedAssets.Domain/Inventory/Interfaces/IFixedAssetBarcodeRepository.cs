
using Accounting.FixedAssets.Domain.Inventory.Entities;

namespace Accounting.FixedAssets.Domain.Inventory.Interfaces;

public interface IFixedAssetBarcodeRepository
{
    Task<FixedAssetBarcode?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid barcodeId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetBarcode?> GetByValueAsync(
        Guid tenantId,
        Guid companyId,
        string barcodeValue,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetBarcode>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetBarcode barcode,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}


using Accounting.FixedAssets.Domain.Inventory.Entities;

namespace Accounting.FixedAssets.Domain.Inventory.Interfaces;

public interface IFixedAssetBarcodeScanRepository
{
    Task AddAsync(
        FixedAssetBarcodeScan scan,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetBarcodeScan>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetBarcodeScan>> GetByBarcodeAsync(
        Guid tenantId,
        Guid companyId,
        Guid barcodeId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

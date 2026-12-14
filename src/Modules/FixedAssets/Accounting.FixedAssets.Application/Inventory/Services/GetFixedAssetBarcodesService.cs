
using Accounting.FixedAssets.Application.Inventory.DTOs;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;

namespace Accounting.FixedAssets.Application.Inventory.Services;

public sealed class GetFixedAssetBarcodesService
{
    private readonly IFixedAssetBarcodeRepository _barcodeRepository;

    public GetFixedAssetBarcodesService(
        IFixedAssetBarcodeRepository barcodeRepository)
    {
        _barcodeRepository = barcodeRepository;
    }

    public async Task<IReadOnlyList<FixedAssetBarcodeResponse>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        var barcodes = await _barcodeRepository.GetByAssetAsync(
            tenantId,
            companyId,
            fixedAssetId,
            cancellationToken);

        return barcodes
            .Select(FixedAssetBarcodeResponse.FromEntity)
            .ToList();
    }
}

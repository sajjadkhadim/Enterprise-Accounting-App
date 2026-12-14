
using Accounting.FixedAssets.Application.Inventory.DTOs;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;

namespace Accounting.FixedAssets.Application.Inventory.Services;

public sealed class GetFixedAssetBarcodeScanHistoryService
{
    private readonly IFixedAssetBarcodeScanRepository _scanRepository;

    public GetFixedAssetBarcodeScanHistoryService(
        IFixedAssetBarcodeScanRepository scanRepository)
    {
        _scanRepository = scanRepository;
    }

    public async Task<IReadOnlyList<FixedAssetBarcodeScanResponse>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty ||
            fixedAssetId == Guid.Empty)
            throw new ArgumentException("Tenant, company, and asset IDs are required.");

        var scans = await _scanRepository.GetByAssetAsync(
            tenantId,
            companyId,
            fixedAssetId,
            cancellationToken);

        return scans
            .Select(FixedAssetBarcodeScanResponse.FromEntity)
            .ToList();
    }
}

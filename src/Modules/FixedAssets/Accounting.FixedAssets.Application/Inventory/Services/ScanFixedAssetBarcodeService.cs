
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Inventory.DTOs;
using Accounting.FixedAssets.Domain.Inventory.Entities;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;

namespace Accounting.FixedAssets.Application.Inventory.Services;

public sealed class ScanFixedAssetBarcodeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFixedAssetBarcodeRepository _barcodeRepository;
    private readonly IFixedAssetBarcodeScanRepository _scanRepository;

    public ScanFixedAssetBarcodeService(
        IUnitOfWork unitOfWork,
        IFixedAssetBarcodeRepository barcodeRepository,
        IFixedAssetBarcodeScanRepository scanRepository)
    {
        _unitOfWork = unitOfWork;
        _barcodeRepository = barcodeRepository;
        _scanRepository = scanRepository;
    }

    public async Task<FixedAssetBarcodeScanResponse> ScanAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        ScanFixedAssetBarcodeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty ||
            userId == Guid.Empty)
            throw new ArgumentException("Tenant, company, and user IDs are required.");

        if (string.IsNullOrWhiteSpace(request.BarcodeValue))
            throw new ArgumentException("Barcode value is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var barcode = await _barcodeRepository.GetByValueAsync(
                tenantId,
                companyId,
                request.BarcodeValue.Trim(),
                ct);

            if (barcode is null || !barcode.IsActive)
                throw new KeyNotFoundException("Active asset barcode was not found.");

            var scan = new FixedAssetBarcodeScan(
                tenantId,
                companyId,
                barcode.FixedAssetId,
                barcode.Id,
                userId,
                request.DeviceIdentifier,
                request.Notes);

            await _scanRepository.AddAsync(scan, ct);
            await _scanRepository.SaveChangesAsync(ct);

            return FixedAssetBarcodeScanResponse.FromEntity(scan);
        }, cancellationToken);
    }
}

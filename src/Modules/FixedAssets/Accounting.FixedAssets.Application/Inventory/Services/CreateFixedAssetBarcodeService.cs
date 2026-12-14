
using Accounting.FixedAssets.Application.Inventory.DTOs;
using Accounting.FixedAssets.Domain.Inventory.Entities;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.FixedAssets.Application.Inventory.Services;

public sealed class CreateFixedAssetBarcodeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFixedAssetBarcodeRepository _barcodeRepository;

    public CreateFixedAssetBarcodeService(
        IUnitOfWork unitOfWork,
        IFixedAssetBarcodeRepository barcodeRepository)
    {
        _unitOfWork = unitOfWork;
        _barcodeRepository = barcodeRepository;
    }

    public async Task<FixedAssetBarcodeResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        string barcodeType,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        var normalizedType = barcodeType?.Trim().ToUpperInvariant();

        if (normalizedType is not ("QR" or "CODE128" or "EAN13"))
            throw new ArgumentException("Unsupported barcode type.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var existingBarcodes = await _barcodeRepository.GetByAssetAsync(
                tenantId,
                companyId,
                fixedAssetId,
                ct);

            var barcodeValue = $"FA-{Guid.NewGuid():N}".ToUpperInvariant();

            var barcode = new FixedAssetBarcode(
                tenantId,
                companyId,
                fixedAssetId,
                barcodeValue,
                normalizedType);

            await _barcodeRepository.AddAsync(barcode, ct);
            await _barcodeRepository.SaveChangesAsync(ct);

            return FixedAssetBarcodeResponse.FromEntity(barcode);
        }, cancellationToken);
    }
}

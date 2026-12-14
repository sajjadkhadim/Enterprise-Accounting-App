
using Accounting.FixedAssets.Domain.Inventory.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.FixedAssets.Application.Inventory.Services;

public sealed class DeactivateFixedAssetBarcodeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFixedAssetBarcodeRepository _barcodeRepository;

    public DeactivateFixedAssetBarcodeService(
        IUnitOfWork unitOfWork,
        IFixedAssetBarcodeRepository barcodeRepository)
    {
        _unitOfWork = unitOfWork;
        _barcodeRepository = barcodeRepository;
    }

    public async Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid barcodeId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty || barcodeId == Guid.Empty)
            throw new ArgumentException("Tenant, company, and barcode IDs are required.");

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var barcode = await _barcodeRepository.GetByIdAsync(
                tenantId,
                companyId,
                barcodeId,
                ct);

            if (barcode is null)
                throw new KeyNotFoundException("Fixed asset barcode was not found.");

            barcode.Deactivate();

            await _barcodeRepository.SaveChangesAsync(ct);

            return true;
        }, cancellationToken);
    }
}

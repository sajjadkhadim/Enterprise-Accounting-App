
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Reconciliation.Entities;
using Accounting.FixedAssets.Domain.Reconciliation.Interfaces;

namespace Accounting.FixedAssets.Application.Reconciliation.Services;

public sealed class RecordFixedAssetOpeningBalanceService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetBalanceHistoryRepository _historyRepository;

    public RecordFixedAssetOpeningBalanceService(
        IFixedAssetRepository assetRepository,
        IFixedAssetBalanceHistoryRepository historyRepository)
    {
        _assetRepository = assetRepository;
        _historyRepository = historyRepository;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly effectiveDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            assetId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and asset are required.");
        }

        var asset = await _assetRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            assetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException("Fixed asset was not found.");

        if (effectiveDate < asset.AcquisitionDate)
            throw new InvalidOperationException(
                "Opening balance date cannot be before the asset acquisition date.");

        var existingHistory = await _historyRepository.GetLatestAsync(
            tenantId,
            assetId,
            effectiveDate,
            cancellationToken);

        if (existingHistory is not null)
            throw new InvalidOperationException(
                "Historical balance records already exist for this asset on or before the requested date.");

        var history = new FixedAssetBalanceHistory(
                tenantId,
                asset.Id,
                companyId,
                accountingBookId,
                asset.CategoryId,
                effectiveDate,
                "OpeningBalance",
                asset.AcquisitionCost,
                asset.AccumulatedDepreciation,
                asset.AccumulatedImpairment,
                asset.RevaluationAdjustment,
                null,
                asset.CurrencyCode);

        await _historyRepository.AddAsync(
            history,
            cancellationToken);
    }
}

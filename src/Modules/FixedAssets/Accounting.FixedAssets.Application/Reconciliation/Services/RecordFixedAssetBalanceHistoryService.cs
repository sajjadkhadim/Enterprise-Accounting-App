
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Reconciliation.Entities;
using Accounting.FixedAssets.Domain.Reconciliation.Interfaces;

namespace Accounting.FixedAssets.Application.Reconciliation.Services;

public sealed class RecordFixedAssetBalanceHistoryService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetBalanceHistoryRepository _historyRepository;

    public RecordFixedAssetBalanceHistoryService(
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
        string movementType,
        Guid? journalEntryId = null,
        CancellationToken cancellationToken = default)
    {
        var asset = await _assetRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            assetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException("Fixed asset was not found.");

        var history = new FixedAssetBalanceHistory(
            tenantId,
            asset.Id,
            asset.CompanyId,
            asset.AccountingBookId,
            asset.CategoryId,
            effectiveDate,
            movementType,
            asset.AcquisitionCost,
            asset.AccumulatedDepreciation,
            asset.AccumulatedImpairment,
            asset.RevaluationAdjustment,
            journalEntryId,
            asset.CurrencyCode);

        await _historyRepository.AddAsync(history, cancellationToken);
    }
}

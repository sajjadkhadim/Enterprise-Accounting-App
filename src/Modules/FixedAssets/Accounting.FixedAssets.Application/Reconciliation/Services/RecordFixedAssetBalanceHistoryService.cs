using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Reconciliation.Entities;
using Accounting.FixedAssets.Domain.Reconciliation.Interfaces;

namespace Accounting.FixedAssets.Application.Reconciliation.Services;

public sealed class RecordFixedAssetBalanceHistoryService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetBalanceHistoryRepository _historyRepository;

    public RecordFixedAssetBalanceHistoryService(
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetBalanceHistoryRepository historyRepository)
    {
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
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

        var category = await _categoryRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            asset.CategoryId,
            cancellationToken);

        if (category is null)
            throw new InvalidOperationException("Fixed asset category was not found.");

        var history = new FixedAssetBalanceHistory(
            tenantId,
            asset.Id,
            companyId,
            accountingBookId,
            asset.CategoryId,
            category.AssetAccountId,
            category.AccumulatedDepreciationAccountId,
            effectiveDate,
            movementType,
            asset.AcquisitionCost,
            asset.AccumulatedDepreciation,
            asset.AccumulatedImpairment,
            asset.RevaluationAdjustment,
            journalEntryId,
            asset.CurrencyCode);

        await _historyRepository.AddAsync(
            history,
            cancellationToken);
    }
}
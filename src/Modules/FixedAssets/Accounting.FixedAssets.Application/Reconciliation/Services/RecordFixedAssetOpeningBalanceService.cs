
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.FixedAssets.Domain.Reconciliation.Entities;
using Accounting.FixedAssets.Domain.Reconciliation.Interfaces;

namespace Accounting.FixedAssets.Application.Reconciliation.Services;

public sealed class RecordFixedAssetOpeningBalanceService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IFixedAssetBalanceHistoryRepository _historyRepository;

    public RecordFixedAssetOpeningBalanceService(
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IFixedAssetBalanceHistoryRepository historyRepository)
    {
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
        _depreciationRepository = depreciationRepository;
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
        ValidateIds(tenantId, companyId, accountingBookId);

        if (assetId == Guid.Empty)
            throw new ArgumentException("Asset ID is required.");

        ValidateDate(effectiveDate);

        var asset = await _assetRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            assetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException("Fixed asset was not found.");

        ValidateAcquisitionDate(asset, effectiveDate);

        await EnsureNoHistoryAsync(
            tenantId,
            asset.Id,
            cancellationToken);

        await RecordAsync(
            asset,
            tenantId,
            effectiveDate,
            cancellationToken);

        await _assetRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> ExecuteForAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly effectiveDate,
        CancellationToken cancellationToken = default)
    {
        ValidateIds(tenantId, companyId, accountingBookId);
        ValidateDate(effectiveDate);

        var assets = await _assetRepository.GetByAccountingBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            effectiveDate,
            cancellationToken);

        foreach (var asset in assets)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ValidateAcquisitionDate(asset, effectiveDate);

            await EnsureNoHistoryAsync(
                tenantId,
                asset.Id,
                cancellationToken);
        }

        foreach (var asset in assets)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await RecordAsync(
                asset,
                tenantId,
                effectiveDate,
                cancellationToken);
        }

        if (assets.Count > 0)
            await _assetRepository.SaveChangesAsync(cancellationToken);

        return assets.Count;
    }

    private async Task EnsureNoHistoryAsync(
        Guid tenantId,
        Guid assetId,
        CancellationToken cancellationToken)
    {
        var existingHistory = await _historyRepository.GetLatestAsync(
            tenantId,
            assetId,
            DateOnly.MaxValue,
            cancellationToken);

        if (existingHistory is not null)
        {
            throw new InvalidOperationException(
                $"Asset {assetId} already has historical balance records. Opening balance initialization is not permitted.");
        }
    }

    private async Task RecordAsync(
        FixedAsset asset,
        Guid tenantId,
        DateOnly effectiveDate,
        CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(
            tenantId,
            asset.CompanyId,
            asset.AccountingBookId,
            asset.CategoryId,
            cancellationToken);

        if (category is null)
        {
            throw new InvalidOperationException(
                $"Category was not found for asset {asset.AssetCode}.");
        }

        // Remove depreciation posted after the requested historical date.
        var depreciationAfterDate =
            await _depreciationRepository.GetPostedDepreciationTotalAfterDateAsync(
                tenantId,
                asset.CompanyId,
                asset.AccountingBookId,
                asset.Id,
                effectiveDate,
                cancellationToken);

        if (depreciationAfterDate < 0 ||
            depreciationAfterDate > asset.AccumulatedDepreciation)
        {
            throw new InvalidOperationException(
                $"Cannot calculate historical accumulated depreciation for asset {asset.AssetCode}. " +
                "The depreciation records do not agree with the current asset balance.");
        }

        var accumulatedDepreciationAsOfDate =
            asset.AccumulatedDepreciation - depreciationAfterDate;

        var history = new FixedAssetBalanceHistory(
            tenantId,
            asset.Id,
            asset.CompanyId,
            asset.AccountingBookId,
            asset.CategoryId,
            category.AssetAccountId,
            category.AccumulatedDepreciationAccountId,
            effectiveDate,
            "OpeningBalance",
            asset.AcquisitionCost,
            accumulatedDepreciationAsOfDate,
            asset.AccumulatedImpairment,
            asset.RevaluationAdjustment,
            null,
            asset.CurrencyCode);

        await _historyRepository.AddAsync(
            history,
            cancellationToken);
    }

    private static void ValidateAcquisitionDate(
        FixedAsset asset,
        DateOnly effectiveDate)
    {
        if (effectiveDate < asset.AcquisitionDate)
        {
            throw new InvalidOperationException(
                $"Opening balance date cannot be before acquisition date for asset {asset.AssetCode}.");
        }
    }

    private static void ValidateIds(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }
    }

    private static void ValidateDate(DateOnly effectiveDate)
    {
        if (effectiveDate == default)
            throw new ArgumentException("Effective date is required.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (effectiveDate < today)
        {
            throw new InvalidOperationException(
                "Opening balance date cannot be in the past when using current asset balances. Use a verified historical balance import instead.");
        }
    }
}

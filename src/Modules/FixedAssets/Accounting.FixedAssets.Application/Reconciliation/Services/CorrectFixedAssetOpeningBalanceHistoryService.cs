
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.FixedAssets.Domain.Reconciliation.Entities;
using Accounting.FixedAssets.Domain.Reconciliation.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Interfaces;

namespace Accounting.FixedAssets.Application.Reconciliation.Services;

public sealed class CorrectFixedAssetOpeningBalanceHistoryService
{
    private const string OpeningBalance = "OpeningBalance";
    private const string CorrectionMovement = "OpeningBalanceCorrection";

    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IFixedAssetBalanceHistoryRepository _historyRepository;

    public CorrectFixedAssetOpeningBalanceHistoryService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IFixedAssetBalanceHistoryRepository historyRepository)
    {
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
        _historyRepository = historyRepository;
    }

    public async Task<int> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly effectiveDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        if (effectiveDate == default)
            throw new ArgumentException("Effective date is required.");

        var histories = await _historyRepository.GetByAccountingBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            effectiveDate,
            cancellationToken);

        var correctedCount = 0;

        foreach (var history in histories)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (history.EffectiveDate != effectiveDate)
                continue;

            if (history.MovementType == CorrectionMovement)
                continue;

            if (history.MovementType != OpeningBalance)
            {
                throw new InvalidOperationException(
                    $"Asset {history.FixedAssetId} does not have an opening-balance snapshot at the requested date.");
            }

            var depreciationAfterDate =
                await _depreciationRepository.GetPostedDepreciationTotalAfterDateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    history.FixedAssetId,
                    effectiveDate,
                    cancellationToken);

            if (depreciationAfterDate < 0 ||
                depreciationAfterDate > history.AccumulatedDepreciation)
            {
                throw new InvalidOperationException(
                    $"Cannot correct historical depreciation for asset {history.FixedAssetId}.");
            }

            if (depreciationAfterDate == 0)
                continue;

            var correctedDepreciation =
                history.AccumulatedDepreciation - depreciationAfterDate;

            var correction = new FixedAssetBalanceHistory(
                tenantId,
                history.FixedAssetId,
                history.CompanyId,
                history.AccountingBookId,
                history.CategoryId,
                history.AssetAccountId,
                history.AccumulatedDepreciationAccountId,
                effectiveDate,
                CorrectionMovement,
                history.AcquisitionCost,
                correctedDepreciation,
                history.AccumulatedImpairment,
                history.RevaluationAdjustment,
                null,
                history.CurrencyCode);

            await _historyRepository.AddAsync(
                correction,
                cancellationToken);

            correctedCount++;
        }

        if (correctedCount > 0)
        {
            await _assetRepository.SaveChangesAsync(cancellationToken);
        }

        return correctedCount;
    }
}


using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class UpdateFixedAssetDepreciationAssumptionsService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationAssumptionsRepository _assumptionsRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFixedAssetDepreciationAssumptionsService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationAssumptionsRepository assumptionsRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _assumptionsRepository = assumptionsRepository;
        _depreciationRepository = depreciationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly effectiveFromDate,
        decimal residualValue,
        DepreciationMethod depreciationMethod,
        DepreciationFrequency depreciationFrequency,
        int usefulLifeMonths,
        decimal? estimatedTotalUnits = null,
        string? productionUnitOfMeasure = null,
        DepreciationAssumptionChangeReason changeReason =
            DepreciationAssumptionChangeReason.ChangeInEstimate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            assetId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and asset IDs are required.");
        }

        if (!Enum.IsDefined(changeReason) ||
            changeReason == DepreciationAssumptionChangeReason.InitialCapitalization)
        {
            throw new ArgumentException(
                "A valid non-initial depreciation assumption change reason is required.");
        }

        if (effectiveFromDate == default)
            throw new ArgumentException("Effective date is required.");

        if (effectiveFromDate > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException(
                "Depreciation assumptions cannot be effective in the future.");

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var asset = await _assetRepository.GetForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    assetId,
                    ct);

                if (asset is null)
                    throw new KeyNotFoundException("Fixed asset not found.");

                if (asset.CapitalizationDate is null ||
                    asset.Status is not (
                        FixedAssetStatus.Active or
                        FixedAssetStatus.FullyDepreciated))
                {
                    throw new InvalidOperationException(
                        "Only capitalized assets can have their depreciation assumptions changed.");
                }

                if (effectiveFromDate <= asset.CapitalizationDate.Value)
                    throw new InvalidOperationException(
                        "A depreciation assumption change must be effective after capitalization.");

                if (effectiveFromDate.Day != 1)
                {
                    throw new ArgumentException(
                        "Depreciation assumptions must become effective on the first day of a month.");
                }

                var current = await _assumptionsRepository.GetCurrentForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    assetId,
                    ct);

                if (current is null)
                    throw new InvalidOperationException(
                        "The current depreciation assumptions record was not found.");

                if (effectiveFromDate <= current.EffectiveFromDate)
                    throw new InvalidOperationException(
                        "The new effective date must be later than the current assumptions effective date.");

                var historicalDepreciations =
                    await _depreciationRepository.GetHistoricalMovementsThroughDateAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        assetId,
                        DateOnly.MaxValue,
                        ct);

                if (historicalDepreciations.Any(x =>
                        x.PeriodEndDate >= effectiveFromDate))
                {
                    throw new InvalidOperationException(
                        "Depreciation assumptions cannot take effect on or before an existing depreciation period. " +
                        "Choose an effective date after the latest recorded depreciation period.");
                }

                var newAssumptions = new FixedAssetDepreciationAssumptions(
                    tenantId,
                    companyId,
                    accountingBookId,
                    assetId,
                    effectiveFromDate,
                    asset.AcquisitionCost,
                    residualValue,
                    depreciationMethod,
                    depreciationFrequency,
                    usefulLifeMonths,
                    estimatedTotalUnits,
                    productionUnitOfMeasure,
                    changeReason);

                current.Close(effectiveFromDate.AddDays(-1));

                asset.UpdateDepreciationSettings(
                    residualValue,
                    depreciationMethod,
                    depreciationFrequency,
                    usefulLifeMonths,
                    estimatedTotalUnits,
                    productionUnitOfMeasure);

                await _assumptionsRepository.AddAsync(newAssumptions, ct);

                await _assetRepository.SaveChangesAsync(ct);
                await _assumptionsRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}

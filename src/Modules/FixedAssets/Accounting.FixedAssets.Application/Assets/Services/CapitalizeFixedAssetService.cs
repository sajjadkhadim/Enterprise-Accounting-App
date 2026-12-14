
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class CapitalizeFixedAssetService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationAssumptionsRepository _assumptionsRepository;
    private readonly IJournalEntryRepository _journalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CapitalizeFixedAssetService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationAssumptionsRepository assumptionsRepository,
        IJournalEntryRepository journalRepository,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _assumptionsRepository = assumptionsRepository;
        _journalRepository = journalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly capitalizationDate,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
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

                if (!asset.AcquisitionJournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "The fixed asset must have an acquisition journal before capitalization.");

                var journal = await _journalRepository.GetByIdAsync(
                    asset.AcquisitionJournalEntryId.Value,
                    tenantId,
                    ct);

                if (journal is null ||
                    journal.CompanyId != companyId ||
                    journal.AccountingBookId != accountingBookId ||
                    journal.JournalSource != JournalSource.FixedAssets ||
                    journal.JournalType != JournalType.Purchase ||
                    journal.Status != JournalStatus.Posted)
                {
                    throw new InvalidOperationException(
                        "The associated fixed asset acquisition journal must be posted before capitalization.");
                }

                if (capitalizationDate != journal.JournalDate)
                    throw new InvalidOperationException(
                        "The capitalization date must match the acquisition journal date.");

                asset.Capitalize(capitalizationDate);

                var assumptions = new FixedAssetDepreciationAssumptions(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    capitalizationDate,
                    asset.AcquisitionCost,
                    asset.ResidualValue,
                    asset.DepreciationMethod,
                    asset.DepreciationFrequency,
                    asset.UsefulLifeMonths,
                    asset.EstimatedTotalUnits,
                    null,
                    DepreciationAssumptionChangeReason.InitialCapitalization);

                await _assumptionsRepository.AddAsync(assumptions, ct);

                await _assetRepository.SaveChangesAsync(ct);
                await _assumptionsRepository.SaveChangesAsync(ct);

                return new FixedAssetResponse(
                    asset.Id,
                    asset.CategoryId,
                    asset.AssetCode,
                    asset.Name,
                    asset.Description,
                    asset.SerialNumber,
                    asset.AcquisitionType,
                    asset.AcquisitionDate,
                    asset.CapitalizationDate!.Value,
                    asset.AcquisitionCost,
                    asset.ResidualValue,
                    asset.AccumulatedDepreciation,
                    asset.NetBookValue,
                    asset.CurrencyCode,
                    asset.DepreciationMethod,
                    asset.DepreciationFrequency,
                    asset.UsefulLifeMonths,
                    asset.EstimatedTotalUnits,
                    asset.ProductionUnitOfMeasure,
                    asset.Status,
                    asset.CreatedAtUtc,
                    asset.UpdatedAtUtc ?? asset.CreatedAtUtc);
            },
            cancellationToken);
    }
}

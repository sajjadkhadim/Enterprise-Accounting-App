
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class CreateFixedAssetDepreciationService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFixedAssetDepreciationService(
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalService,
        SubmitJournalForApprovalService submitJournalService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
        _depreciationRepository = depreciationRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalService = createJournalService;
        _submitJournalService = submitJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetDepreciationResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        CreateFixedAssetDepreciationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
            throw new ArgumentException(
                "Tenant, company, book, and user IDs are required.");

        if (request.PeriodStartDate == default ||
            request.PeriodEndDate < request.PeriodStartDate)
            throw new ArgumentException("Invalid depreciation period.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var asset = await _assetRepository.GetForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    request.FixedAssetId,
                    ct);

                if (asset is null)
                    throw new InvalidOperationException(
                        "Fixed asset was not found.");

                if (asset.Status != Domain.Assets.Enums.FixedAssetStatus.Active)
                    throw new InvalidOperationException(
                        "Only active assets can receive depreciation.");

                if (asset.DepreciationMethod == DepreciationMethod.UnitsOfProduction)
                {
                    if (!asset.EstimatedTotalUnits.HasValue ||
                        asset.EstimatedTotalUnits.Value <= 0)
                        throw new InvalidOperationException(
                            "The asset's estimated production capacity is not configured.");

                    if (!request.UnitsProduced.HasValue ||
                        request.UnitsProduced.Value <= 0)
                        throw new ArgumentException(
                            "Units produced are required and must be greater than zero for Units of Production depreciation.");

                    if (request.UnitsProduced.Value >
                        asset.EstimatedTotalUnits.Value)
                        throw new ArgumentException(
                            "Units produced cannot exceed the asset's estimated total production capacity.");

                    var previouslyRecordedUnits =
                        await _depreciationRepository.GetTotalUnitsProducedAsync(
                            tenantId,
                            companyId,
                            accountingBookId,
                            asset.Id,
                            ct);

                    if (previouslyRecordedUnits + request.UnitsProduced.Value >
                        asset.EstimatedTotalUnits.Value)
                        throw new InvalidOperationException(
                            "Cumulative production units would exceed the asset's estimated total production capacity.");
                }
                else if (request.UnitsProduced.HasValue)
                {
                    throw new ArgumentException(
                        "Units produced can only be supplied for Units of Production depreciation.");
                }

                if (request.DepreciationAmount <= 0 ||
                    request.DepreciationAmount >
                    asset.DepreciableAmount - asset.AccumulatedDepreciation)
                    throw new InvalidOperationException(
                        "Depreciation amount exceeds the remaining depreciable amount.");

                if (asset.CapitalizationDate.HasValue &&
                    request.PeriodEndDate < asset.CapitalizationDate.Value)
                    throw new InvalidOperationException(
                        "Depreciation period cannot end before capitalization.");

                var existing = await _depreciationRepository.GetByAssetAndPeriodAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    request.PeriodStartDate,
                    request.PeriodEndDate,
                    ct);

                if (existing is not null)
                    throw new InvalidOperationException(
                        "A depreciation record already exists for this asset and period.");

                var category = await _categoryRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.CategoryId,
                    ct);

                if (category is null || !category.IsActive)
                    throw new InvalidOperationException(
                        "The fixed asset category is unavailable or inactive.");

                var accumulatedBefore = asset.AccumulatedDepreciation;
                var unitsProduced = request.UnitsProduced ?? 0m;

                var depreciation = new FixedAssetDepreciation(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    request.PeriodStartDate,
                    request.PeriodEndDate,
                    request.DepreciationAmount,
                    accumulatedBefore,
                    unitsProduced);

                var journalNumber = await _journalNumberGenerator.GenerateNextAsync(
                    tenantId,
                    accountingBookId,
                    request.PeriodEndDate,
                    ct);

                var journal = new JournalEntry(
                    tenantId,
                    companyId,
                    accountingBookId,
                    journalNumber,
                    $"Fixed asset depreciation - {asset.AssetCode}",
                    request.PeriodEndDate,
                    JournalType.Depreciation,
                    JournalSource.FixedAssets);

                var amount = new Money(
                    request.DepreciationAmount,
                    asset.CurrencyCode);

                journal.AddLine(
                    category.DepreciationExpenseAccountId,
                    $"Depreciation expense - {asset.AssetCode}",
                    amount,
                    Money.Zero(asset.CurrencyCode),
                    CashFlowActivity.Excluded);

                journal.AddLine(
                    category.AccumulatedDepreciationAccountId,
                    $"Accumulated depreciation - {asset.AssetCode}",
                    Money.Zero(asset.CurrencyCode),
                    amount,
                    CashFlowActivity.Excluded);

                if (!journal.IsBalanced())
                    throw new InvalidOperationException(
                        "The depreciation journal is not balanced.");

                await _createJournalService.ExecuteWithinTransactionAsync(
                    journal,
                    tenantId,
                    userId,
                    ct);

                await _submitJournalService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId,
                    userId,
                    ct);

                depreciation.AssociateJournalEntry(journal.Id);

                await _depreciationRepository.AddAsync(depreciation, ct);
                await _depreciationRepository.SaveChangesAsync(ct);

                return new FixedAssetDepreciationResponse(
                    depreciation.Id,
                    depreciation.FixedAssetId,
                    depreciation.PeriodStartDate,
                    depreciation.PeriodEndDate,
                    depreciation.DepreciationAmount,
                    depreciation.AccumulatedDepreciationBefore,
                    depreciation.AccumulatedDepreciationAfter,
                    depreciation.UnitsProduced,
                    journal.Id,
                    depreciation.Status,
                    depreciation.CreatedAtUtc,
                    depreciation.PostedAtUtc,
                    depreciation.ReversedAtUtc);
            },
            cancellationToken);
    }
}

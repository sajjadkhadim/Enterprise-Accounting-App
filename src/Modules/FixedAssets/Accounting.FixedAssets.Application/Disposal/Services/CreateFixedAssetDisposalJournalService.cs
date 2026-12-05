
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class CreateFixedAssetDisposalJournalService
{
    private readonly IFixedAssetDisposalRepository _disposalRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetDisposalSettingsRepository _settingsRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalService;

    public CreateFixedAssetDisposalJournalService(
        IFixedAssetDisposalRepository disposalRepository,
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetDisposalSettingsRepository settingsRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalService)
    {
        _disposalRepository = disposalRepository;
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
        _settingsRepository = settingsRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalService = createJournalService;
    }

    public async Task<FixedAssetDisposalJournalResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CreateFixedAssetDisposalJournalRequest request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and user are required.");
        }

        var disposal = await _disposalRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.DisposalId,
            cancellationToken);

        if (disposal is null)
            throw new InvalidOperationException("Disposal was not found.");

        if (disposal.PostedAtUtc.HasValue ||
            disposal.JournalEntryId.HasValue)
        {
            throw new InvalidOperationException(
                "A journal has already been created for this disposal.");
        }

        var asset = await _assetRepository.GetForUpdateAsync(
            tenantId,
            companyId,
            accountingBookId,
            disposal.FixedAssetId,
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
            throw new InvalidOperationException(
                "Fixed asset category was not found.");

        var settings = await _settingsRepository.GetByCompanyAndBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        if (settings is null || !settings.IsActive)
            throw new InvalidOperationException(
                "Active fixed asset disposal settings are required.");

        var adjustedAssetCost =
            disposal.OriginalCost
            - disposal.AccumulatedImpairment
            + disposal.RevaluationAdjustment;

        if (adjustedAssetCost < 0)
            throw new InvalidOperationException(
                "The adjusted asset cost cannot be negative.");

        var journalNumber = await _journalNumberGenerator.GenerateNextAsync(
            tenantId,
            accountingBookId,
            disposal.DisposalDate,
            cancellationToken);

        var journal = new JournalEntry(
            tenantId,
            companyId,
            accountingBookId,
            journalNumber,
            $"Fixed asset disposal - {asset.AssetCode}",
            disposal.DisposalDate,
            JournalType.Adjustment,
            JournalSource.FixedAssets);

        var currency = disposal.CurrencyCode;

        if (disposal.AccumulatedDepreciation > 0)
        {
            journal.AddLine(
                category.AccumulatedDepreciationAccountId,
                "Clear accumulated depreciation",
                new Money(disposal.AccumulatedDepreciation, currency),
                new Money(0, currency),
                CashFlowActivity.Excluded);
        }

        if (disposal.DisposalProceeds > 0)
        {
            journal.AddLine(
                settings.DisposalProceedsAccountId,
                "Disposal proceeds",
                new Money(disposal.DisposalProceeds, currency),
                new Money(0, currency),
                CashFlowActivity.Excluded);
        }

        if (disposal.GainOrLoss < 0)
        {
            journal.AddLine(
                settings.LossOnDisposalAccountId,
                "Loss on disposal",
                new Money(Math.Abs(disposal.GainOrLoss), currency),
                new Money(0, currency),
                CashFlowActivity.Excluded);
        }

        journal.AddLine(
            category.AssetAccountId,
            "Remove adjusted fixed asset cost",
            new Money(0, currency),
            new Money(adjustedAssetCost, currency),
            CashFlowActivity.Excluded);

        if (disposal.GainOrLoss > 0)
        {
            journal.AddLine(
                settings.GainOnDisposalAccountId,
                "Gain on disposal",
                new Money(0, currency),
                new Money(disposal.GainOrLoss, currency),
                CashFlowActivity.Excluded);
        }

        if (!journal.IsBalanced())
            throw new InvalidOperationException(
                "The fixed asset disposal journal is not balanced.");

        await _createJournalService.ExecuteAsync(
            journal,
            tenantId,
            userId,
            cancellationToken);

        disposal.AssociateJournalEntry(journal.Id);

        await _disposalRepository.SaveChangesAsync(cancellationToken);

        return new FixedAssetDisposalJournalResponse(
            disposal.Id,
            journal.Id,
            journal.JournalNumber,
            disposal.NetBookValue,
            disposal.DisposalProceeds,
            disposal.GainOrLoss,
            journal.Status.ToString());
    }
}

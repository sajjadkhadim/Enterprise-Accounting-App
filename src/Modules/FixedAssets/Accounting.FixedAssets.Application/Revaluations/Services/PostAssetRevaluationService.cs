
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class PostAssetRevaluationService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IAssetRevaluationSettingsRepository _settingsRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalService;
    private readonly PostJournalEntryService _postJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public PostAssetRevaluationService(
        IAssetRevaluationRepository revaluationRepository,
        IAssetRevaluationAuditLogRepository auditRepository,
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IAssetRevaluationSettingsRepository settingsRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalService,
        PostJournalEntryService postJournalService,
        IUnitOfWork unitOfWork)
    {
        _revaluationRepository = revaluationRepository;
        _auditRepository = auditRepository;
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
        _settingsRepository = settingsRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalService = createJournalService;
        _postJournalService = postJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            revaluationId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var revaluation =
                    await _revaluationRepository.GetForUpdateAsync(
                        tenantId, companyId, accountingBookId,
                        revaluationId, ct)
                    ?? throw new InvalidOperationException(
                        "Asset revaluation was not found.");

                if (revaluation.Status != AssetRevaluationStatus.Approved)
                    throw new InvalidOperationException(
                        "Only approved revaluations can be posted.");

                var asset =
                    await _assetRepository.GetForUpdateAsync(
                        tenantId, companyId, accountingBookId,
                        revaluation.FixedAssetId, ct)
                    ?? throw new InvalidOperationException(
                        "Fixed asset was not found.");

                if (asset.Status is not
                    (Domain.Assets.Enums.FixedAssetStatus.Active or
                     Domain.Assets.Enums.FixedAssetStatus.FullyDepreciated))
                {
                    throw new InvalidOperationException(
                        "Only active or fully depreciated assets can be revalued.");
                }

                var category =
                    await _categoryRepository.GetByIdAsync(
                        tenantId, companyId, accountingBookId,
                        asset.CategoryId, ct)
                    ?? throw new InvalidOperationException(
                        "Fixed asset category was not found.");

                var settings =
                    await _settingsRepository.GetByCompanyAndBookAsync(
                        tenantId, companyId, accountingBookId, ct)
                    ?? throw new InvalidOperationException(
                        "Asset revaluation settings have not been configured.");

                if (!settings.IsActive)
                    throw new InvalidOperationException(
                        "Asset revaluation settings are inactive.");

                if (asset.NetBookValue != revaluation.PreviousCarryingValue)
                    throw new InvalidOperationException(
                        "The asset carrying value has changed since this revaluation was created. Revise the revaluation before posting.");

                if (revaluation.RevaluationType ==
                    AssetRevaluationType.ImpairmentReversal)
                {
                    throw new InvalidOperationException(
                        "Impairment reversals are disabled until the historical no-impairment carrying-value ceiling is implemented.");
                }

                var journalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        accountingBookId,
                        revaluation.RevaluationDate,
                        ct);

                var journal = new JournalEntry(
                    tenantId,
                    companyId,
                    accountingBookId,
                    journalNumber,
                    $"Fixed asset {revaluation.RevaluationType}: {asset.AssetCode}",
                    revaluation.RevaluationDate,
                    JournalType.Adjustment,
                    JournalSource.FixedAssets);

                var amount = Math.Abs(revaluation.AdjustmentAmount);
                var zero = new Money(0m, revaluation.CurrencyCode);
                var value = new Money(amount, revaluation.CurrencyCode);

                switch (revaluation.RevaluationType)
                {
                    case AssetRevaluationType.UpwardRevaluation:
                        journal.AddLine(
                            category.AssetAccountId,
                            "Increase in fixed asset carrying value",
                            value,
                            zero,
                            CashFlowActivity.Excluded);

                        journal.AddLine(
                            settings.RevaluationSurplusAccountId,
                            "Revaluation surplus",
                            zero,
                            value,
                            CashFlowActivity.Excluded);
                        break;

                    case AssetRevaluationType.DownwardRevaluation:
                        journal.AddLine(
                            settings.RevaluationDeficitAccountId,
                            "Revaluation deficit",
                            value,
                            zero,
                            CashFlowActivity.Excluded);

                        journal.AddLine(
                            category.AssetAccountId,
                            "Decrease in fixed asset carrying value",
                            zero,
                            value,
                            CashFlowActivity.Excluded);
                        break;

                    case AssetRevaluationType.Impairment:
                        journal.AddLine(
                            settings.ImpairmentLossAccountId,
                            "Fixed asset impairment loss",
                            value,
                            zero,
                            CashFlowActivity.Excluded);

                        journal.AddLine(
                            category.AssetAccountId,
                            "Reduction in fixed asset carrying value",
                            zero,
                            value,
                            CashFlowActivity.Excluded);
                        break;

                    default:
                        throw new InvalidOperationException(
                            "Unsupported revaluation type.");
                }

                if (!journal.IsBalanced())
                    throw new InvalidOperationException(
                        "Generated revaluation journal is not balanced.");

                await _createJournalService.ExecuteWithinTransactionAsync(
                    journal, tenantId, userId, ct);

                // The journal must pass through the normal approval workflow.
                // It is intentionally not posted here.
                revaluation.AssociateJournalEntry(journal.Id);

                await _revaluationRepository.SaveChangesAsync(ct);

                return journal.Id;
            },
            cancellationToken);
    }
}

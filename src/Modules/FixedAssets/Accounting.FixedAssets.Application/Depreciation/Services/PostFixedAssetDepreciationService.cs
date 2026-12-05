
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class PostFixedAssetDepreciationService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IJournalEntryRepository _journalRepository;
    private readonly PostJournalEntryService _postJournalService;
    private readonly RecordFixedAssetBalanceHistoryService _balanceHistoryService;
    private readonly IUnitOfWork _unitOfWork;

    public PostFixedAssetDepreciationService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IJournalEntryRepository journalRepository,
        PostJournalEntryService postJournalService,
        RecordFixedAssetBalanceHistoryService balanceHistoryService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
        _journalRepository = journalRepository;
        _postJournalService = postJournalService;
        _balanceHistoryService = balanceHistoryService;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetDepreciationResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid depreciationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            depreciationId == Guid.Empty ||
            userId == Guid.Empty)
            throw new ArgumentException("Required identifiers are missing.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var depreciation = await _depreciationRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    depreciationId,
                    ct);

                if (depreciation is null)
                    throw new KeyNotFoundException(
                        "Depreciation record was not found.");

                if (depreciation.Status != DepreciationEntryStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft depreciation records can be posted.");

                if (!depreciation.JournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "The depreciation record has no associated journal entry.");

                var asset = await _assetRepository.GetForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    depreciation.FixedAssetId,
                    ct);

                if (asset is null)
                    throw new InvalidOperationException(
                        "Fixed asset was not found.");

                if (asset.Status != FixedAssetStatus.Active)
                    throw new InvalidOperationException(
                        "Only active fixed assets can receive depreciation.");

                if (asset.AccumulatedDepreciation !=
                    depreciation.AccumulatedDepreciationBefore)
                    throw new InvalidOperationException(
                        "The asset depreciation balance has changed since this depreciation record was created. Recalculate depreciation before posting.");

                if (depreciation.NetBookValueBefore.HasValue &&
                    asset.NetBookValue != depreciation.NetBookValueBefore.Value)
                    throw new InvalidOperationException(
                        "The asset carrying value has changed since this depreciation record was created. Recalculate depreciation before posting.");

                var journal = await _journalRepository.GetByIdAsync(
                    depreciation.JournalEntryId.Value,
                    tenantId,
                    ct);

                if (journal is null)
                    throw new InvalidOperationException(
                        "The associated journal entry was not found.");

                if (journal.CompanyId != companyId ||
                    journal.AccountingBookId != accountingBookId ||
                    journal.JournalDate != depreciation.PeriodEndDate ||
                    journal.JournalType != JournalType.Depreciation ||
                    journal.JournalSource != JournalSource.FixedAssets)
                    throw new InvalidOperationException(
                        "The associated journal does not match this depreciation record.");

                if (journal.Status != JournalStatus.Approved)
                    throw new InvalidOperationException(
                        "The depreciation journal must be approved before posting.");

                await _postJournalService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId,
                    userId,
                    ct);

                asset.RecordDepreciation(depreciation.DepreciationAmount);
                depreciation.Post(journal.Id);

                await _balanceHistoryService.ExecuteAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    depreciation.PeriodEndDate,
                    "Depreciation",
                    journal.Id,
                    ct);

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
                    depreciation.JournalEntryId,
                    depreciation.Status,
                    depreciation.CreatedAtUtc,
                    depreciation.PostedAtUtc,
                    depreciation.ReversedAtUtc);
            },
            cancellationToken);
    }
}

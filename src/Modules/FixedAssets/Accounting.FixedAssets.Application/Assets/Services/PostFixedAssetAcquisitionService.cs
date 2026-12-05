
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class PostFixedAssetAcquisitionService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IJournalEntryRepository _journalRepository;
    private readonly PostJournalEntryService _postJournalEntryService;
    private readonly RecordFixedAssetBalanceHistoryService _balanceHistoryService;
    private readonly IUnitOfWork _unitOfWork;

    public PostFixedAssetAcquisitionService(
        IFixedAssetRepository assetRepository,
        IJournalEntryRepository journalRepository,
        PostJournalEntryService postJournalEntryService,
        RecordFixedAssetBalanceHistoryService balanceHistoryService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _journalRepository = journalRepository;
        _postJournalEntryService = postJournalEntryService;
        _balanceHistoryService = balanceHistoryService;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            assetId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, asset and user IDs are required.");
        }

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
                    throw new KeyNotFoundException(
                        "Fixed asset not found.");

                if (!asset.AcquisitionJournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "The fixed asset has no associated acquisition journal.");

                var journal = await _journalRepository.GetByIdAsync(
                    asset.AcquisitionJournalEntryId.Value,
                    tenantId,
                    ct);

                if (journal is null)
                    throw new InvalidOperationException(
                        "The associated acquisition journal was not found.");

                if (journal.CompanyId != companyId ||
                    journal.AccountingBookId != accountingBookId)
                {
                    throw new InvalidOperationException(
                        "The acquisition journal does not belong to this company and accounting book.");
                }

                if (journal.JournalSource !=
                    Accounting.GeneralLedger.Domain.Journals.Enums.JournalSource.FixedAssets)
                {
                    throw new InvalidOperationException(
                        "The associated journal is not a fixed asset acquisition journal.");
                }

                if (journal.JournalType !=
                    Accounting.GeneralLedger.Domain.Journals.Enums.JournalType.Purchase)
                {
                    throw new InvalidOperationException(
                        "The associated journal is not a purchase journal.");
                }

                if (asset.CapitalizationDate.HasValue)
                    throw new InvalidOperationException(
                        "This fixed asset has already been capitalized.");

                await _postJournalEntryService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId,
                    userId,
                    ct);

                asset.Capitalize(journal.JournalDate);

                await _balanceHistoryService.ExecuteAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    assetId,
                    journal.JournalDate,
                    "Acquisition",
                    journal.Id,
                    ct);

                await _assetRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}

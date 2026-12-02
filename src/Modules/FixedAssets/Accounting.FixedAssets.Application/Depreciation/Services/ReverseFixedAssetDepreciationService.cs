
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class ReverseFixedAssetDepreciationService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IJournalEntryRepository _journalRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly ReverseJournalEntryService _reverseJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public ReverseFixedAssetDepreciationService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IJournalEntryRepository journalRepository,
        IJournalNumberGenerator journalNumberGenerator,
        ReverseJournalEntryService reverseJournalService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
        _journalRepository = journalRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _reverseJournalService = reverseJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ReverseFixedAssetDepreciationResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid depreciationId,
        Guid userId,
        DateOnly reversalDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            depreciationId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, depreciation, and user IDs are required.");
        }

        if (reversalDate == default)
            throw new ArgumentException("Reversal date is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var depreciation =
                await _depreciationRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    depreciationId,
                    ct);

            if (depreciation is null)
                throw new KeyNotFoundException(
                    "Depreciation record not found.");

            if (depreciation.Status != DepreciationEntryStatus.Posted)
                throw new InvalidOperationException(
                    "Only posted depreciation entries can be reversed.");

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
                throw new KeyNotFoundException(
                    "Fixed asset not found.");

            var originalJournal =
                await _journalRepository.GetByIdAsync(
                    depreciation.JournalEntryId.Value,
                    tenantId,
                    ct);

            if (originalJournal is null)
                throw new KeyNotFoundException(
                    "Original depreciation journal was not found.");

            if (originalJournal.CompanyId != companyId ||
                originalJournal.AccountingBookId != accountingBookId)
            {
                throw new InvalidOperationException(
                    "The original journal does not belong to this company and accounting book.");
            }

            if (asset.AccumulatedDepreciation <
                depreciation.DepreciationAmount)
            {
                throw new InvalidOperationException(
                    "Asset accumulated depreciation is less than the amount being reversed.");
            }

            if (asset.AccumulatedDepreciation !=
                depreciation.AccumulatedDepreciationAfter)
            {
                throw new InvalidOperationException(
                    "The asset balance has changed since this depreciation was posted. Reverse later depreciation entries first.");
            }

            var reversalJournalNumber =
                await _journalNumberGenerator.GenerateNextAsync(
                    tenantId,
                    accountingBookId,
                    reversalDate,
                    ct);

            var reversalJournalId =
                await _reverseJournalService.ExecuteWithinTransactionAsync(
                    originalJournal.Id,
                    tenantId,
                    userId,
                    reversalJournalNumber,
                    reversalDate,
                    ct);

            asset.ReverseDepreciation(
                depreciation.DepreciationAmount);

            depreciation.Reverse();

            await _depreciationRepository.SaveChangesAsync(ct);

            return new ReverseFixedAssetDepreciationResponse(
                depreciation.Id,
                asset.Id,
                originalJournal.Id,
                reversalJournalId,
                depreciation.DepreciationAmount,
                asset.AccumulatedDepreciation,
                asset.NetBookValue,
                depreciation.Status,
                depreciation.ReversedAtUtc!.Value);
        }, cancellationToken);
    }
}

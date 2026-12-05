
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class CreateFixedAssetAcquisitionService
    : IFixedAssetAcquisitionService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFixedAssetAcquisitionService(
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalEntryService,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalEntryService = createJournalEntryService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAcquisitionJournalAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        CreateFixedAssetAcquisitionJournalRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book and user IDs are required.");
        }

        if (request.AssetId == Guid.Empty)
            throw new ArgumentException("Asset ID is required.");

        if (request.OffsetAccountId == Guid.Empty)
            throw new ArgumentException("Offset account ID is required.");

        if (request.JournalDate == default)
            throw new ArgumentException("Journal date is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async transactionToken =>
            {
                var asset = await _assetRepository.GetForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    request.AssetId,
                    transactionToken);

                if (asset is null)
                    throw new InvalidOperationException(
                        "The specified fixed asset was not found.");

                if (asset.AcquisitionJournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "An acquisition journal is already associated with this asset.");

                var category = await _categoryRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.CategoryId,
                    transactionToken);

                if (category is null)
                    throw new InvalidOperationException(
                        "The fixed asset category was not found.");

                if (!category.IsActive)
                    throw new InvalidOperationException(
                        "The fixed asset category is inactive.");

                if (category.AssetAccountId == request.OffsetAccountId)
                    throw new InvalidOperationException(
                        "The offset account cannot be the same as the asset account.");

                var journalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        accountingBookId,
                        request.JournalDate,
                        transactionToken);

                var journal = new JournalEntry(
                    tenantId,
                    companyId,
                    accountingBookId,
                    journalNumber,
                    $"Fixed asset acquisition - {asset.AssetCode} - {asset.Name}",
                    request.JournalDate,
                    JournalType.Purchase,
                    JournalSource.FixedAssets);

                var acquisitionAmount = new Money(
                    asset.AcquisitionCost,
                    asset.CurrencyCode);

                var zeroAmount = Money.Zero(asset.CurrencyCode);

                journal.AddLine(
                    category.AssetAccountId,
                    $"Acquisition of fixed asset {asset.AssetCode}",
                    acquisitionAmount,
                    zeroAmount,
                    CashFlowActivity.Excluded);

                journal.AddLine(
                    request.OffsetAccountId,
                    $"Offset for fixed asset acquisition {asset.AssetCode}",
                    zeroAmount,
                    acquisitionAmount,
                    CashFlowActivity.Excluded);

                await _createJournalEntryService
                    .ExecuteWithinTransactionAsync(
                        journal,
                        tenantId,
                        userId,
                        transactionToken);

                asset.AssociateAcquisitionJournal(journal.Id);

                await _assetRepository.SaveChangesAsync(
                    transactionToken);

                return journal.Id;
            },
            cancellationToken);
    }
}

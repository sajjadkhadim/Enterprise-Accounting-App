
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Accounting.FixedAssets.Domain.Impairment.Enums;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class CreateFixedAssetImpairmentJournalService
{
    private readonly IFixedAssetImpairmentRepository _impairmentRepository;
    private readonly IFixedAssetImpairmentAccountsRepository _accountsRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFixedAssetImpairmentJournalService(
        IFixedAssetImpairmentRepository impairmentRepository,
        IFixedAssetImpairmentAccountsRepository accountsRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalService,
        SubmitJournalForApprovalService submitJournalService,
        IUnitOfWork unitOfWork)
    {
        _impairmentRepository = impairmentRepository;
        _accountsRepository = accountsRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalService = createJournalService;
        _submitJournalService = submitJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid impairmentId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        if (impairmentId == Guid.Empty ||
            tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
            throw new ArgumentException("Required identifiers are missing.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var impairment = await _impairmentRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    impairmentId,
                    ct);

                if (impairment is null)
                    throw new KeyNotFoundException("Impairment was not found.");

                if (impairment.CompanyId != companyId ||
                    impairment.AccountingBookId != accountingBookId)
                    throw new InvalidOperationException(
                        "The impairment does not belong to the selected company and accounting book.");

                if (impairment.Status != AssetImpairmentStatus.Approved)
                    throw new InvalidOperationException(
                        "Only approved impairments can generate journal entries.");

                if (impairment.JournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "A journal entry is already associated with this impairment.");

                var accounts = await _accountsRepository.GetAsync(
                    tenantId,
                    companyId,
                    accountingBookId);

                if (accounts is null)
                    throw new InvalidOperationException(
                        "Impairment accounts have not been configured.");

                var journalNumber = await _journalNumberGenerator.GenerateNextAsync(
                    tenantId,
                    accountingBookId,
                    impairment.AssessmentDate,
                    ct);

                var journal = new JournalEntry(
                    tenantId,
                    companyId,
                    accountingBookId,
                    journalNumber,
                    $"Fixed asset impairment {impairment.Id}",
                    impairment.AssessmentDate,
                    JournalType.Adjustment,
                    JournalSource.FixedAssets);

                var amount = new Money(
                    impairment.ImpairmentAmount,
                    currencyCode);

                if (impairment.ImpairmentType == AssetImpairmentType.Initial)
                {
                    journal.AddLine(
                        accounts.ImpairmentLossAccountId,
                        "Fixed asset impairment loss",
                        amount,
                        Money.Zero(currencyCode),
                        CashFlowActivity.Excluded);

                    journal.AddLine(
                        accounts.AccumulatedImpairmentAccountId,
                        "Accumulated impairment",
                        Money.Zero(currencyCode),
                        amount,
                        CashFlowActivity.Excluded);
                }
                else if (impairment.ImpairmentType == AssetImpairmentType.Reversal)
                {
                    journal.AddLine(
                        accounts.AccumulatedImpairmentAccountId,
                        "Reversal of accumulated impairment",
                        amount,
                        Money.Zero(currencyCode),
                        CashFlowActivity.Excluded);

                    journal.AddLine(
                        accounts.ImpairmentReversalAccountId,
                        "Impairment reversal",
                        Money.Zero(currencyCode),
                        amount,
                        CashFlowActivity.Excluded);
                }
                else
                {
                    throw new InvalidOperationException(
                        "Unsupported impairment type.");
                }

                await _createJournalService.ExecuteWithinTransactionAsync(
                    journal,
                    tenantId,
                    userId,
                    ct);

                impairment.AssociateJournalEntry(journal.Id);

                await _submitJournalService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId,
                    userId,
                    ct);

                await _impairmentRepository.SaveChangesAsync(ct);

                return journal.Id;
            },
            cancellationToken);
    }
}


using Accounting.AccountsReceivable.Domain.CreditNotes.Enums;
using Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsReceivable.Domain.Settings.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.Domain.ChartOfAccounts.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.AccountsReceivable.Application.CreditNotes.Services;

public sealed class PostCustomerCreditNoteService
{
    private readonly ICustomerCreditNoteRepository _creditNoteRepository;
    private readonly IAccountsReceivableSettingsRepository _settingsRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;

    public PostCustomerCreditNoteService(
        ICustomerCreditNoteRepository creditNoteRepository,
        IAccountsReceivableSettingsRepository settingsRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        CreateJournalEntryService createJournalEntryService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService)
    {
        _creditNoteRepository = creditNoteRepository;
        _settingsRepository = settingsRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _createJournalEntryService = createJournalEntryService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
    }

    public async Task<Guid> ExecuteAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (creditNoteId == Guid.Empty ||
            tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Credit note, tenant, company, and user IDs are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            ct => ExecuteWithinTransactionAsync(
                creditNoteId,
                tenantId,
                companyId,
                userId,
                ct),
            cancellationToken);
    }

    private async Task<Guid> ExecuteWithinTransactionAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var creditNote = await _creditNoteRepository.GetForUpdateAsync(
            creditNoteId,
            tenantId,
            companyId,
            cancellationToken);

        if (creditNote is null)
            throw new InvalidOperationException(
                "Customer credit note was not found.");

        if (creditNote.Status != CustomerCreditNoteStatus.Approved)
            throw new InvalidOperationException(
                "Only approved customer credit notes can be posted.");

        if (creditNote.TotalAmount <= 0)
            throw new InvalidOperationException(
                "Customer credit note total must be greater than zero.");

        var settings = await _settingsRepository.GetAsync(
            tenantId,
            companyId,
            creditNote.AccountingBookId,
            cancellationToken);

        if (settings is null)
            throw new InvalidOperationException(
                "Accounts Receivable settings have not been configured.");

        var revenueAccountIds = creditNote.Lines
            .Select(x => x.AccountId)
            .Distinct()
            .ToList();

        if (!await _creditNoteRepository.AccountsAreValidAsync(
                revenueAccountIds,
                tenantId,
                creditNote.AccountingBookId,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "One or more credit note revenue accounts do not belong to the credit note accounting book.");
        }

        var receivableAccount = await GetAccountAsync(
            settings.ReceivableControlAccountId,
            tenantId,
            cancellationToken);

        if (receivableAccount.AccountType != AccountType.Asset)
            throw new InvalidOperationException(
                "The receivables control account must be an asset account.");

        Account? outputVatAccount = null;

        if (creditNote.TaxTotal > 0)
        {
            if (!settings.OutputVatAccountId.HasValue)
                throw new InvalidOperationException(
                    "Output VAT account is not configured.");

            outputVatAccount = await GetAccountAsync(
                settings.OutputVatAccountId.Value,
                tenantId,
                cancellationToken);

            if (outputVatAccount.AccountType != AccountType.Liability)
                throw new InvalidOperationException(
                    "The output VAT account must be a liability account.");
        }

        var revenueAccounts = new Dictionary<Guid, Account>();

        foreach (var accountId in revenueAccountIds)
        {
            var account = await GetAccountAsync(
                accountId,
                tenantId,
                cancellationToken);

            if (account.AccountType != AccountType.Revenue)
                throw new InvalidOperationException(
                    $"Account {account.Code} is not a revenue account.");

            revenueAccounts.Add(accountId, account);
        }

        var journal = new JournalEntry(
            tenantId,
            companyId,
            creditNote.AccountingBookId,
            $"ARCN-{Guid.NewGuid():N}",
            $"Customer credit note {creditNote.CreditNoteNumber}",
            creditNote.CreditNoteDate,
            JournalType.Sales,
            JournalSource.AccountsReceivable);

        var currency = creditNote.CurrencyCode;

        // Debit revenue accounts.
        foreach (var line in creditNote.Lines)
        {
            var account = revenueAccounts[line.AccountId];

            journal.AddLine(
                account.Id,
                line.Description,
                new Money(line.Subtotal, currency),
                Money.Zero(currency),
                MapCashFlowActivity(account.CashFlowCategory));
        }

        // Debit Output VAT payable.
        if (creditNote.TaxTotal > 0 && outputVatAccount is not null)
        {
            journal.AddLine(
                outputVatAccount.Id,
                $"Output VAT adjustment - {creditNote.CreditNoteNumber}",
                new Money(creditNote.TaxTotal, currency),
                Money.Zero(currency),
                CashFlowActivity.Excluded);
        }

        // Credit Accounts Receivable control account.
        journal.AddLine(
            receivableAccount.Id,
            $"Receivable adjustment - {creditNote.CreditNoteNumber}",
            Money.Zero(currency),
            new Money(creditNote.TotalAmount, currency),
            CashFlowActivity.Excluded);

        if (!journal.IsBalanced())
            throw new InvalidOperationException(
                "Customer credit note journal entry is not balanced.");

        await _createJournalEntryService.ExecuteWithinTransactionAsync(
            journal,
            tenantId,
            userId,
            cancellationToken);

        await _submitJournalService.ExecuteWithinTransactionAsync(
            journal.Id,
            tenantId,
            userId,
            cancellationToken);

        await _approveJournalService.ExecuteWithinTransactionAsync(
            journal.Id,
            tenantId,
            userId,
            cancellationToken);

        await _postJournalService.ExecuteWithinTransactionAsync(
            journal.Id,
            tenantId,
            userId,
            cancellationToken);

        creditNote.MarkAsPosted(journal.Id);

        await _creditNoteRepository.SaveChangesAsync(cancellationToken);

        return journal.Id;
    }

    private async Task<Account> GetAccountAsync(
        Guid accountId,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(
            accountId,
            tenantId,
            cancellationToken);

        if (account is null ||
            !account.IsActive ||
            !account.IsPostingAllowed)
        {
            throw new InvalidOperationException(
                $"Account {accountId} is invalid or unavailable for posting.");
        }

        return account;
    }

    private static CashFlowActivity MapCashFlowActivity(
        CashFlowCategory category)
    {
        return category switch
        {
            CashFlowCategory.Operating => CashFlowActivity.Operating,
            CashFlowCategory.Investing => CashFlowActivity.Investing,
            CashFlowCategory.Financing => CashFlowActivity.Financing,
            _ => CashFlowActivity.Excluded
        };
    }
}

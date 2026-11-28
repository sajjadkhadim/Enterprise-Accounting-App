
using Accounting.AccountsPayable.Domain.CreditNotes.Enums;
using Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsPayable.Domain.Configuration.Repositories;
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.Domain.ChartOfAccounts.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.AccountsPayable.Application.CreditNotes.Services;

public sealed class PostSupplierCreditNoteService
{
    private readonly ISupplierCreditNoteRepository _creditNoteRepository;
    private readonly IAccountsPayableSettingsRepository _settingsRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;

    public PostSupplierCreditNoteService(
        ISupplierCreditNoteRepository creditNoteRepository,
        IAccountsPayableSettingsRepository settingsRepository,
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

    public async Task ExecuteAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (creditNoteId == Guid.Empty)
            throw new ArgumentException("Credit note ID is required.");

        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                await ExecuteWithinTransactionAsync(
                    creditNoteId,
                    tenantId,
                    companyId,
                    userId,
                    ct);

                return true;
            },
            cancellationToken);
    }

    private async Task ExecuteWithinTransactionAsync(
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
            throw new KeyNotFoundException("Supplier credit note not found.");

        if (creditNote.Status != SupplierCreditNoteStatus.Approved)
            throw new InvalidOperationException(
                "Only approved supplier credit notes can be posted.");

        if (creditNote.TotalAmount <= 0)
            throw new InvalidOperationException(
                "Supplier credit note total must be greater than zero.");

        var settings = await _settingsRepository.GetAsync(
            tenantId,
            companyId,
            creditNote.AccountingBookId,
            cancellationToken);

        if (settings is null)
            throw new InvalidOperationException(
                "Accounts Payable settings have not been configured for this accounting book.");

        var payableAccount = await GetAccountAsync(
            settings.PayableControlAccountId,
            tenantId,
            cancellationToken);

        var inputVatAccount = settings.InputVatAccountId.HasValue
            ? await GetAccountAsync(
                settings.InputVatAccountId.Value,
                tenantId,
                cancellationToken)
            : null;

        if (creditNote.TaxTotal > 0 && inputVatAccount is null)
            throw new InvalidOperationException(
                "An Input VAT account must be configured before posting a credit note containing tax.");

        // Create the purchase credit journal.
        var journal = new JournalEntry(
            tenantId,
            companyId,
            creditNote.AccountingBookId,
            $"APCN-{Guid.NewGuid():N}",
            $"Supplier credit note {creditNote.CreditNoteNumber}",
            creditNote.CreditNoteDate,
            JournalType.Purchase,
            JournalSource.AccountsPayable);

        // Debit Accounts Payable to reduce the supplier liability.
        journal.AddLine(
            payableAccount.Id,
            $"Accounts payable - {creditNote.CreditNoteNumber}",
            new Money(creditNote.TotalAmount, creditNote.CurrencyCode),
            Money.Zero(creditNote.CurrencyCode),
            MapCashFlowActivity(payableAccount.CashFlowCategory));

        // Credit the original expense or asset accounts.
        foreach (var line in creditNote.Lines)
        {
            if (line.Subtotal <= 0)
                continue;

            var account = await GetAccountAsync(
                line.AccountId,
                tenantId,
                cancellationToken);

            journal.AddLine(
                line.AccountId,
                line.Description,
                Money.Zero(creditNote.CurrencyCode),
                new Money(line.Subtotal, creditNote.CurrencyCode),
                MapCashFlowActivity(account.CashFlowCategory));
        }

        // Credit Input VAT to reverse the original input tax.
        if (creditNote.TaxTotal > 0)
        {
            journal.AddLine(
                inputVatAccount!.Id,
                "Input VAT reversal",
                Money.Zero(creditNote.CurrencyCode),
                new Money(creditNote.TaxTotal, creditNote.CurrencyCode),
                MapCashFlowActivity(inputVatAccount.CashFlowCategory));
        }

        if (!journal.IsBalanced())
            throw new InvalidOperationException(
                "The supplier credit note journal is not balanced.");

        // Post the GL journal within the existing transaction.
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

        // Record the GL reference and post the credit note atomically.
        creditNote.SetJournalEntry(journal.Id);
        creditNote.MarkAsPosted();

        await _creditNoteRepository.SaveChangesAsync(cancellationToken);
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

        if (account is null)
            throw new InvalidOperationException(
                $"Account {accountId} could not be found.");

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

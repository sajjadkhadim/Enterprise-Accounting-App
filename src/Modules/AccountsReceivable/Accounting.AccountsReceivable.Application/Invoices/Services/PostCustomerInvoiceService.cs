
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.AccountsReceivable.Domain.Invoices.Interfaces;
using Accounting.AccountsReceivable.Domain.Settings.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.Domain.ChartOfAccounts.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.AccountsReceivable.Application.Invoices.Services;

public sealed class PostCustomerInvoiceService
{
    private readonly ICustomerInvoiceRepository _invoiceRepository;
    private readonly IAccountsReceivableSettingsRepository _settingsRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;

    public PostCustomerInvoiceService(
        ICustomerInvoiceRepository invoiceRepository,
        IAccountsReceivableSettingsRepository settingsRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        CreateJournalEntryService createJournalEntryService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService)
    {
        _invoiceRepository = invoiceRepository;
        _settingsRepository = settingsRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _createJournalEntryService = createJournalEntryService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
    }

    public async Task<Guid> ExecuteAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (invoiceId == Guid.Empty ||
            tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Invoice, tenant, company, and user IDs are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            ct => ExecuteWithinTransactionAsync(
                invoiceId, tenantId, companyId, userId, ct),
            cancellationToken);
    }

    private async Task<Guid> ExecuteWithinTransactionAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetForUpdateAsync(
            invoiceId, tenantId, companyId, cancellationToken);

        if (invoice is null)
            throw new InvalidOperationException("Customer invoice was not found.");

        if (invoice.Status != CustomerInvoiceStatus.Approved)
            throw new InvalidOperationException(
                "Only approved customer invoices can be posted.");

        if (invoice.TotalAmount <= 0)
            throw new InvalidOperationException(
                "Customer invoice total must be greater than zero.");

        var settings = await _settingsRepository.GetAsync(
            tenantId,
            companyId,
            invoice.AccountingBookId,
            cancellationToken);

        if (settings is null)
            throw new InvalidOperationException(
                "Accounts Receivable settings have not been configured.");

        var revenueAccountIds = invoice.Lines
            .Select(x => x.AccountId)
            .Distinct()
            .ToList();

        if (!await _invoiceRepository.AccountsBelongToAccountingBookAsync(
                revenueAccountIds,
                tenantId,
                invoice.AccountingBookId,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "One or more invoice revenue accounts do not belong to the invoice accounting book.");
        }

        var receivableAccount = await GetAccountAsync(
            settings.ReceivableControlAccountId,
            tenantId,
            cancellationToken);

        if (receivableAccount.AccountType != AccountType.Asset)
            throw new InvalidOperationException(
                "The receivables control account must be an asset account.");

        Account? outputVatAccount = null;

        if (invoice.TaxTotal > 0)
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
                accountId, tenantId, cancellationToken);

            if (account.AccountType != AccountType.Revenue)
                throw new InvalidOperationException(
                    $"Account {account.Code} is not a revenue account.");

            revenueAccounts.Add(accountId, account);
        }

        var journal = new JournalEntry(
            tenantId,
            companyId,
            invoice.AccountingBookId,
            $"ARINV-{Guid.NewGuid():N}",
            $"Customer invoice {invoice.InvoiceNumber}",
            invoice.InvoiceDate,
            JournalType.Sales,
            JournalSource.AccountsReceivable);

        var currency = invoice.CurrencyCode;

        // Debit Accounts Receivable control account.
        journal.AddLine(
            receivableAccount.Id,
            $"Receivable - {invoice.InvoiceNumber}",
            new Money(invoice.TotalAmount, currency),
            Money.Zero(currency),
            CashFlowActivity.Excluded);

        // Credit revenue accounts.
        foreach (var line in invoice.Lines)
        {
            var account = revenueAccounts[line.AccountId];

            journal.AddLine(
                account.Id,
                line.Description,
                Money.Zero(currency),
                new Money(line.Subtotal, currency),
                MapCashFlowActivity(account.CashFlowCategory));
        }

        // Credit Output VAT payable.
        if (invoice.TaxTotal > 0 && outputVatAccount is not null)
        {
            journal.AddLine(
                outputVatAccount.Id,
                $"Output VAT - {invoice.InvoiceNumber}",
                Money.Zero(currency),
                new Money(invoice.TaxTotal, currency),
                CashFlowActivity.Excluded);
        }

        if (!journal.IsBalanced())
            throw new InvalidOperationException(
                "Customer invoice journal entry is not balanced.");

        await _createJournalEntryService.ExecuteWithinTransactionAsync(
            journal, tenantId, userId, cancellationToken);

        await _submitJournalService.ExecuteWithinTransactionAsync(
            journal.Id, tenantId, userId, cancellationToken);

        await _approveJournalService.ExecuteWithinTransactionAsync(
            journal.Id, tenantId, userId, cancellationToken);

        await _postJournalService.ExecuteWithinTransactionAsync(
            journal.Id, tenantId, userId, cancellationToken);

        invoice.MarkAsPosted(journal.Id);

        await _invoiceRepository.SaveChangesAsync(cancellationToken);

        return journal.Id;
    }

    private async Task<Account> GetAccountAsync(
        Guid accountId,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(
            accountId, tenantId, cancellationToken);

        if (account is null || !account.IsActive || !account.IsPostingAllowed)
            throw new InvalidOperationException(
                $"Account {accountId} is invalid or unavailable for posting.");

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

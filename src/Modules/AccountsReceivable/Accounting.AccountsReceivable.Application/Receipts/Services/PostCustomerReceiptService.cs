
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Interfaces;
using Accounting.AccountsReceivable.Domain.Settings.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.Domain.ChartOfAccounts.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.AccountsReceivable.Application.Receipts.Services;

public sealed class PostCustomerReceiptService
{
    private readonly ICustomerReceiptRepository _receiptRepository;
    private readonly IAccountsReceivableSettingsRepository _settingsRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;

    public PostCustomerReceiptService(
        ICustomerReceiptRepository receiptRepository,
        IAccountsReceivableSettingsRepository settingsRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        CreateJournalEntryService createJournalEntryService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService)
    {
        _receiptRepository = receiptRepository;
        _settingsRepository = settingsRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _createJournalEntryService = createJournalEntryService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
    }

    public async Task<Guid> ExecuteAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (receiptId == Guid.Empty ||
            tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Receipt, tenant, company and user IDs are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            ct => ExecuteWithinTransactionAsync(
                receiptId, tenantId, companyId, userId, ct),
            cancellationToken);
    }

    private async Task<Guid> ExecuteWithinTransactionAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var receipt = await _receiptRepository.GetForUpdateAsync(
            receiptId, tenantId, companyId, cancellationToken);

        if (receipt is null)
            throw new InvalidOperationException(
                "Customer receipt was not found.");

        if (receipt.Status != CustomerReceiptStatus.Draft)
            throw new InvalidOperationException(
                "Only draft customer receipts can be posted.");

        if (receipt.TotalAmount <= 0 || receipt.Allocations.Count == 0)
            throw new InvalidOperationException(
                "Receipt must have at least one allocation and a positive total.");

        var orderedAllocations = receipt.Allocations
            .OrderBy(x => x.CustomerInvoiceId)
            .ToList();

        var lockedInvoices = new Dictionary<Guid, (CustomerInvoice Invoice, decimal Outstanding)>();

        foreach (var allocation in orderedAllocations)
        {
            var invoice = await _receiptRepository.GetInvoiceForUpdateAsync(
                allocation.CustomerInvoiceId,
                tenantId,
                companyId,
                cancellationToken);

            if (invoice is null)
                throw new InvalidOperationException(
                    $"Customer invoice '{allocation.CustomerInvoiceId}' was not found.");

            if (invoice.CustomerId != receipt.CustomerId ||
                invoice.AccountingBookId != receipt.AccountingBookId ||
                invoice.CurrencyCode != receipt.CurrencyCode)
            {
                throw new InvalidOperationException(
                    "The customer invoice does not match the receipt customer, accounting book, or currency.");
            }

            if (invoice.Status is not (
                CustomerInvoiceStatus.Posted or
                CustomerInvoiceStatus.PartiallyPaid or
                CustomerInvoiceStatus.Overdue))
            {
                throw new InvalidOperationException(
                    $"Customer invoice '{invoice.InvoiceNumber}' is not available for receipt allocation.");
            }

            var outstanding = await _receiptRepository.GetInvoiceOutstandingBalanceAsync(
                invoice.Id,
                tenantId,
                cancellationToken);

            if (allocation.Amount > outstanding)
            {
                throw new InvalidOperationException(
                    $"Allocation amount for invoice '{invoice.InvoiceNumber}' exceeds its outstanding balance of {outstanding:N2}.");
            }

            lockedInvoices.Add(
                allocation.CustomerInvoiceId,
                (invoice, outstanding));
        }

        var settings = await _settingsRepository.GetAsync(
            tenantId,
            companyId,
            receipt.AccountingBookId,
            cancellationToken);

        if (settings is null)
            throw new InvalidOperationException(
                "Accounts Receivable settings have not been configured.");

        var receivableAccount = await GetAccountAsync(
            settings.ReceivableControlAccountId,
            tenantId,
            cancellationToken);

        if (receivableAccount.AccountType != AccountType.Asset)
            throw new InvalidOperationException(
                "Receivables control account must be an asset account.");

        var bankAccount = await GetAccountAsync(
            receipt.BankAccountId,
            tenantId,
            cancellationToken);

        if (bankAccount.AccountType != AccountType.Asset)
            throw new InvalidOperationException(
                "Bank account must be an asset account.");

        var journal = new JournalEntry(
            tenantId,
            companyId,
            receipt.AccountingBookId,
            $"ARREC-{Guid.NewGuid():N}",
            $"Customer receipt {receipt.ReceiptNumber}",
            receipt.ReceiptDate,
            JournalType.CashReceipt,
            JournalSource.AccountsReceivable);

        var currency = receipt.CurrencyCode;

        journal.AddLine(
            bankAccount.Id,
            $"Customer receipt - {receipt.ReceiptNumber}",
            new Money(receipt.TotalAmount, currency),
            Money.Zero(currency),
            CashFlowActivity.Operating);

        journal.AddLine(
            receivableAccount.Id,
            $"Receivables settlement - {receipt.ReceiptNumber}",
            Money.Zero(currency),
            new Money(receipt.TotalAmount, currency),
            CashFlowActivity.Excluded);

        if (!journal.IsBalanced())
            throw new InvalidOperationException(
                "Customer receipt journal entry is not balanced.");

        await _createJournalEntryService.ExecuteWithinTransactionAsync(
            journal, tenantId, userId, cancellationToken);

        await _submitJournalService.ExecuteWithinTransactionAsync(
            journal.Id, tenantId, userId, cancellationToken);

        await _approveJournalService.ExecuteWithinTransactionAsync(
            journal.Id, tenantId, userId, cancellationToken);

        await _postJournalService.ExecuteWithinTransactionAsync(
            journal.Id, tenantId, userId, cancellationToken);

        receipt.Post(journal.Id);

        foreach (var allocation in receipt.Allocations)
        {
            var lockedInvoice = lockedInvoices[allocation.CustomerInvoiceId];

            var remainingBalance = Math.Max(
                0m,
                lockedInvoice.Outstanding - allocation.Amount);

            lockedInvoice.Invoice.UpdatePaymentStatus(remainingBalance);
        }

        await _receiptRepository.SaveChangesAsync(cancellationToken);

        return journal.Id;
    }

    private async Task<Accounting.Domain.ChartOfAccounts.Entities.Account>
        GetAccountAsync(
            Guid accountId,
            Guid tenantId,
            CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(
            accountId, tenantId, cancellationToken);

        if (account is null ||
            !account.IsActive ||
            !account.IsPostingAllowed)
        {
            throw new InvalidOperationException(
                $"Account {accountId} is invalid or unavailable for posting.");
        }

        return account;
    }
}

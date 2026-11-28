
using Accounting.AccountsPayable.Domain.Bills.Entities;
using Accounting.AccountsPayable.Domain.Bills.Enums;
using Accounting.AccountsPayable.Domain.Bills.Repositories;
using Accounting.AccountsPayable.Domain.Configuration.Repositories;
using Accounting.AccountsPayable.Domain.Payments.Entities;
using Accounting.AccountsPayable.Domain.Payments.Enums;
using Accounting.AccountsPayable.Domain.Payments.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.Domain.ChartOfAccounts.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.AccountsPayable.Application.Payments.Services;

public sealed class PostSupplierPaymentService
{
    private readonly ISupplierPaymentRepository _paymentRepository;
    private readonly ISupplierBillRepository _billRepository;
    private readonly IAccountsPayableSettingsRepository _settingsRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;

    public PostSupplierPaymentService(
        ISupplierPaymentRepository paymentRepository,
        ISupplierBillRepository billRepository,
        IAccountsPayableSettingsRepository settingsRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        CreateJournalEntryService createJournalEntryService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService)
    {
        _paymentRepository = paymentRepository;
        _billRepository = billRepository;
        _settingsRepository = settingsRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _createJournalEntryService = createJournalEntryService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
    }

    public async Task ExecuteAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (paymentId == Guid.Empty)
            throw new ArgumentException("Payment ID is required.");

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
                    paymentId,
                    tenantId,
                    companyId,
                    userId,
                    ct);

                return true;
            },
            cancellationToken);
    }

    private async Task ExecuteWithinTransactionAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        // Lock the payment to prevent concurrent posting.
        var payment = await _paymentRepository.GetForUpdateAsync(
            paymentId,
            tenantId,
            companyId,
            cancellationToken);

        if (payment is null)
            throw new KeyNotFoundException("Supplier payment not found.");

        if (payment.Status != SupplierPaymentStatus.Draft)
            throw new InvalidOperationException(
                "Only draft supplier payments can be posted.");

        if (payment.Allocations.Count == 0 || payment.TotalAmount <= 0)
            throw new InvalidOperationException(
                "The payment must have valid bill allocations.");

        // Validate the cash/bank account.
        if (!await _paymentRepository.BankAccountIsValidAsync(
                payment.BankAccountId,
                tenantId,
                payment.AccountingBookId,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "The selected cash/bank account is not a valid posting account.");
        }

        // Load AP control account configuration.
        var settings = await _settingsRepository.GetAsync(
            tenantId,
            companyId,
            payment.AccountingBookId,
            cancellationToken);

        if (settings is null)
            throw new InvalidOperationException(
                "Accounts Payable settings have not been configured for this accounting book.");

        var payableAccount = await GetAccountAsync(
            settings.PayableControlAccountId,
            tenantId,
            cancellationToken);

        var bankAccount = await GetAccountAsync(
            payment.BankAccountId,
            tenantId,
            cancellationToken);

        // Lock allocated bills in a consistent order to reduce deadlocks.
        var allocations = payment.Allocations
            .OrderBy(x => x.SupplierBillId)
            .ToList();

        var lockedBills = new List<(SupplierBill Bill, decimal OutstandingAfterPayment)>();

        foreach (var allocation in allocations)
        {
            var bill = await _billRepository.GetForUpdateAsync(
                allocation.SupplierBillId,
                tenantId,
                companyId,
                cancellationToken);

            if (bill is null)
                throw new InvalidOperationException(
                    $"Allocated supplier bill {allocation.SupplierBillId} was not found.");

            if (bill.AccountingBookId != payment.AccountingBookId ||
                bill.SupplierId != payment.SupplierId ||
                bill.CurrencyCode != payment.CurrencyCode)
            {
                throw new InvalidOperationException(
                    "An allocated bill does not match the payment's supplier, accounting book, or currency.");
            }

            if (bill.Status != BillStatus.Posted &&
                bill.Status != BillStatus.PartiallyPaid)
            {
                throw new InvalidOperationException(
                    $"Bill {bill.BillNumber} is not available for payment.");
            }

            // This query includes posted payments only. The current payment
            // is still Draft, so its allocation has not yet reduced the balance.
            var outstanding = await _paymentRepository.GetBillOutstandingBalanceAsync(
                bill.Id,
                tenantId,
                companyId,
                cancellationToken);

            if (allocation.Amount > outstanding)
                throw new InvalidOperationException(
                    $"Payment allocation for bill {bill.BillNumber} exceeds its outstanding balance of {outstanding}.");

            lockedBills.Add((
                bill,
                decimal.Round(outstanding - allocation.Amount, 2)));
        }

        // Create the supplier payment journal.
        var journal = new JournalEntry(
            tenantId,
            companyId,
            payment.AccountingBookId,
            $"APPAY-{Guid.NewGuid():N}",
            $"Supplier payment {payment.PaymentNumber}",
            payment.PaymentDate,
            JournalType.CashPayment,
            JournalSource.AccountsPayable);

        // Debit Accounts Payable for the total allocated amount.
        journal.AddLine(
            payableAccount.Id,
            $"Supplier payment {payment.PaymentNumber}",
            new Money(payment.TotalAmount, payment.CurrencyCode),
            Money.Zero(payment.CurrencyCode),
            MapCashFlowActivity(payableAccount.CashFlowCategory));

        // Credit the cash/bank account.
        journal.AddLine(
            bankAccount.Id,
            $"Payment {payment.PaymentNumber}",
            Money.Zero(payment.CurrencyCode),
            new Money(payment.TotalAmount, payment.CurrencyCode),
            MapCashFlowActivity(bankAccount.CashFlowCategory));

        if (!journal.IsBalanced())
            throw new InvalidOperationException(
                "The supplier payment journal is not balanced.");

        // Complete the GL workflow inside this existing transaction.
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

        // Update bill payment statuses.
        foreach (var item in lockedBills)
        {
            item.Bill.UpdatePaymentStatus(item.OutstandingAfterPayment);
        }

        // Link the journal and mark the payment as posted.
        payment.SetJournalEntry(journal.Id);
        payment.MarkAsPosted();

        await _billRepository.SaveChangesAsync(cancellationToken);
        await _paymentRepository.SaveChangesAsync(cancellationToken);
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

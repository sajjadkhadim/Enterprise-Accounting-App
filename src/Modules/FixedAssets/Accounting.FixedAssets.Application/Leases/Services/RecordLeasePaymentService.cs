
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;
using Accounting.Domain.Common.Interfaces;
using Accounting.Domain.ChartOfAccounts.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class RecordLeasePaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILeasePaymentScheduleRepository _scheduleRepository;
    private readonly ILeasePaymentTransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IChartOfAccountsRepository _chartRepository;
    private readonly IFixedAssetLeaseRepository _leaseRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly SubmitJournalForApprovalService _submitJournalForApprovalService;

    public RecordLeasePaymentService(
        IUnitOfWork unitOfWork,
        ILeasePaymentScheduleRepository scheduleRepository,
        ILeasePaymentTransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        IChartOfAccountsRepository chartRepository,
        IFixedAssetLeaseRepository leaseRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalEntryService,
        SubmitJournalForApprovalService submitJournalForApprovalService)
    {
        _unitOfWork = unitOfWork;
        _scheduleRepository = scheduleRepository;
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _chartRepository = chartRepository;
        _leaseRepository = leaseRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalEntryService = createJournalEntryService;
        _submitJournalForApprovalService = submitJournalForApprovalService;
    }

    public async Task<LeasePaymentTransaction> RecordAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        Guid scheduleId,
        Guid cashAccountId,
        Guid userId,
        DateOnly paymentDate,
        decimal amount,
        string currencyCode,
        string? paymentReference,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            leaseId == Guid.Empty ||
            scheduleId == Guid.Empty ||
            cashAccountId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        if (paymentDate == default)
            throw new ArgumentException("Payment date is required.");

        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "A valid three-character currency code is required.");
        }

        currencyCode = currencyCode.Trim().ToUpperInvariant();

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var cashAccount = await _accountRepository.GetByIdAsync(
                cashAccountId, tenantId, ct);

            if (cashAccount is null)
                throw new KeyNotFoundException("Cash account was not found.");

            if (!cashAccount.IsActive ||
                !cashAccount.IsPostingAllowed ||
                cashAccount.ParentAccountId is not null ||
                await _accountRepository.HasChildrenAsync(cashAccountId, ct) ||
                !cashAccount.IsCashOrCashEquivalent)
            {
                throw new InvalidOperationException(
                    "The selected account must be an active, posting-enabled cash or cash-equivalent leaf account.");
            }

            var chart = await _chartRepository.GetByIdAsync(
                cashAccount.ChartOfAccountsId, tenantId, ct);

            if (chart is null ||
                !chart.IsActive ||
                chart.AccountingBookId != accountingBookId)
            {
                throw new InvalidOperationException(
                    "The cash account must belong to an active chart in the selected accounting book.");
            }

            var lease = await _leaseRepository.GetByIdAsync(
                tenantId, companyId, accountingBookId, leaseId, ct);

            if (lease is null)
                throw new KeyNotFoundException("Lease was not found.");

            if (!lease.LeaseLiabilityAccountId.HasValue ||
                lease.LeaseLiabilityAccountId.Value == Guid.Empty ||
                !lease.InterestExpenseAccountId.HasValue ||
                lease.InterestExpenseAccountId.Value == Guid.Empty)
            {
                throw new InvalidOperationException(
                    "Lease liability and interest expense accounts must be configured.");
            }

            var schedule = await _scheduleRepository.GetByIdAsync(
                tenantId, companyId, accountingBookId, scheduleId, ct);

            if (schedule is null || schedule.LeaseId != leaseId)
                throw new KeyNotFoundException(
                    "Lease payment schedule was not found.");

            if (!string.Equals(
                schedule.CurrencyCode,
                currencyCode,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Payment currency must match the scheduled lease payment currency.");
            }

            var remainingPayment = schedule.PaymentAmount - schedule.AmountPaid;

            if (amount > remainingPayment)
                throw new InvalidOperationException(
                    "Payment amount exceeds the remaining scheduled payment.");

            if (schedule.PaymentAmount <= 0)
                throw new InvalidOperationException(
                    "The scheduled payment amount must be greater than zero.");

            // Allocate partial payments proportionally between principal and interest.
            var principalPaidBefore = Math.Round(
                schedule.PrincipalPayment * schedule.AmountPaid /
                schedule.PaymentAmount, 2, MidpointRounding.AwayFromZero);

            var interestPaidBefore = schedule.AmountPaid - principalPaidBefore;

            var remainingPrincipal = schedule.PrincipalPayment - principalPaidBefore;
            var remainingInterest = schedule.InterestExpense - interestPaidBefore;

            decimal principalAmount;
            decimal interestAmount;

            if (amount == remainingPayment)
            {
                principalAmount = remainingPrincipal;
                interestAmount = remainingInterest;
            }
            else
            {
                principalAmount = Math.Round(
                    remainingPrincipal * amount / remainingPayment,
                    2,
                    MidpointRounding.AwayFromZero);

                interestAmount = amount - principalAmount;
            }

            if (principalAmount < 0 || interestAmount < 0 ||
                principalAmount + interestAmount != amount)
            {
                throw new InvalidOperationException(
                    "The payment could not be allocated correctly between principal and interest.");
            }

            var transaction = new LeasePaymentTransaction(
                tenantId,
                companyId,
                accountingBookId,
                leaseId,
                scheduleId,
                cashAccountId,
                paymentDate,
                amount,
                currencyCode,
                paymentReference);

            await _transactionRepository.AddAsync(transaction, ct);

            var journalNumber = await _journalNumberGenerator.GenerateNextAsync(
                tenantId,
                accountingBookId,
                paymentDate,
                ct);

            var journal = new JournalEntry(
                tenantId,
                companyId,
                accountingBookId,
                journalNumber,
                $"Lease payment - {lease.LeaseNumber} - {paymentReference ?? transaction.Id.ToString()}",
                paymentDate,
                JournalType.CashPayment,
                JournalSource.FixedAssets);

            if (principalAmount > 0)
            {
                journal.AddLine(
                    lease.LeaseLiabilityAccountId.Value,
                    "Lease liability principal payment",
                    new Money(principalAmount, currencyCode),
                    new Money(0m, currencyCode),
                    CashFlowActivity.Financing);

                journal.AddLine(
                    cashAccountId,
                    "Cash paid against lease principal",
                    new Money(0m, currencyCode),
                    new Money(principalAmount, currencyCode),
                    CashFlowActivity.Financing);
            }

            if (interestAmount > 0)
            {
                journal.AddLine(
                    lease.InterestExpenseAccountId.Value,
                    "Lease interest expense",
                    new Money(interestAmount, currencyCode),
                    new Money(0m, currencyCode),
                    CashFlowActivity.Operating);

                journal.AddLine(
                    cashAccountId,
                    "Cash paid against lease interest",
                    new Money(0m, currencyCode),
                    new Money(interestAmount, currencyCode),
                    CashFlowActivity.Operating);
            }

            if (!journal.IsBalanced())
                throw new InvalidOperationException(
                    "The lease payment journal is not balanced.");

            await _createJournalEntryService.ExecuteWithinTransactionAsync(
                journal, tenantId, userId, ct);

            await _submitJournalForApprovalService.ExecuteWithinTransactionAsync(
                journal.Id, tenantId, userId, ct);

            transaction.AssociateJournalEntry(journal.Id);

            await _transactionRepository.SaveChangesAsync(ct);

            return transaction;

        }, cancellationToken);
    }
}

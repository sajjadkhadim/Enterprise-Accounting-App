
using Accounting.AccountsPayable.Domain.Bills.Repositories;
using Accounting.AccountsPayable.Domain.Payments.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.AccountsPayable.Application.Payments.Services;

public sealed class ReverseSupplierPaymentService
{
    private readonly ISupplierPaymentRepository _paymentRepository;
    private readonly ISupplierBillRepository _billRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ReverseJournalEntryService _reverseJournalEntryService;

    public ReverseSupplierPaymentService(
        ISupplierPaymentRepository paymentRepository,
        ISupplierBillRepository billRepository,
        IUnitOfWork unitOfWork,
        ReverseJournalEntryService reverseJournalEntryService)
    {
        _paymentRepository = paymentRepository;
        _billRepository = billRepository;
        _unitOfWork = unitOfWork;
        _reverseJournalEntryService = reverseJournalEntryService;
    }

    public async Task<Guid> ExecuteAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        DateOnly reversalDate,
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

        return await _unitOfWork.ExecuteInTransactionAsync(
            ct => ExecuteWithinTransactionAsync(
                paymentId,
                tenantId,
                companyId,
                userId,
                reversalDate,
                ct),
            cancellationToken);
    }

    private async Task<Guid> ExecuteWithinTransactionAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        DateOnly reversalDate,
        CancellationToken cancellationToken)
    {
        var payment = await _paymentRepository.GetForUpdateAsync(
            paymentId,
            tenantId,
            companyId,
            cancellationToken);

        if (payment is null)
            throw new InvalidOperationException("Supplier payment was not found.");

        if (payment.Status !=
            Accounting.AccountsPayable.Domain.Payments.Enums.SupplierPaymentStatus.Posted)
        {
            throw new InvalidOperationException(
                "Only posted supplier payments can be reversed.");
        }

        if (!payment.JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "The supplier payment has no associated General Ledger journal.");

        var allocations = payment.Allocations
            .OrderBy(x => x.SupplierBillId)
            .ToList();

        if (allocations.Count == 0)
            throw new InvalidOperationException(
                "The supplier payment has no bill allocations.");

        var lockedBills = new Dictionary<Guid,
            Accounting.AccountsPayable.Domain.Bills.Entities.SupplierBill>();

        var outstandingBalances = new Dictionary<Guid, decimal>();

        foreach (var allocation in allocations)
        {
            if (lockedBills.ContainsKey(allocation.SupplierBillId))
                continue;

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
                    "An allocated bill does not match the supplier payment.");
            }

            var outstanding = await _paymentRepository.GetBillOutstandingBalanceAsync(
                bill.Id,
                tenantId,
                companyId,
                cancellationToken);

            lockedBills.Add(bill.Id, bill);
            outstandingBalances.Add(bill.Id, outstanding);
        }

        var reversalJournalNumber = $"APPAY-REV-{Guid.NewGuid():N}";

        var reversalJournalId =
            await _reverseJournalEntryService.ExecuteWithinTransactionAsync(
                payment.JournalEntryId.Value,
                tenantId,
                userId,
                reversalJournalNumber,
                reversalDate,
                cancellationToken);

        payment.MarkAsReversed(reversalJournalId);

        foreach (var allocation in allocations)
        {
            var bill = lockedBills[allocation.SupplierBillId];

            var restoredOutstanding =
                outstandingBalances[allocation.SupplierBillId] +
                allocation.Amount;

            bill.UpdatePaymentStatus(restoredOutstanding);
        }

        await _billRepository.SaveChangesAsync(cancellationToken);
        await _paymentRepository.SaveChangesAsync(cancellationToken);

        return reversalJournalId;
    }
}

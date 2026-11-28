using Accounting.AccountsPayable.Domain.Payments.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.AccountsPayable.Domain.Payments.Entities;

public class SupplierPayment : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public Guid AccountingBookId { get; private set; }

    public Guid SupplierId { get; private set; }

    public string PaymentNumber { get; private set; } = string.Empty;

    public DateOnly PaymentDate { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public Guid BankAccountId { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public SupplierPaymentMethod PaymentMethod { get; private set; }

    public SupplierPaymentStatus Status { get; private set; }

    public Guid? ReversalJournalEntryId { get; private set; }

    public DateTime? ReversedAtUtc { get; private set; }

    private readonly List<SupplierPaymentAllocation> _allocations = new();

    public IReadOnlyCollection<SupplierPaymentAllocation> Allocations =>
        _allocations.AsReadOnly();

    public decimal TotalAmount =>
        _allocations.Sum(x => x.Amount);

    public DateTime CreatedAtUtc { get; private set; }

    private SupplierPayment()
    {
    }

    public SupplierPayment(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid supplierId,
        string paymentNumber,
        DateOnly paymentDate,
        string currencyCode,
        Guid bankAccountId,
        SupplierPaymentMethod paymentMethod)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (supplierId == Guid.Empty)
            throw new ArgumentException("Supplier ID is required.");

        if (string.IsNullOrWhiteSpace(paymentNumber))
            throw new ArgumentException("Payment number is required.");

        if (paymentNumber.Length > 50)
            throw new ArgumentException("Payment number cannot exceed 50 characters.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account is required.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException(
                "A valid three-character currency code is required.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        SupplierId = supplierId;
        PaymentNumber = paymentNumber.Trim();
        PaymentDate = paymentDate;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        BankAccountId = bankAccountId;
        PaymentMethod = paymentMethod;
        Status = SupplierPaymentStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddAllocation(
        Guid supplierBillId,
        decimal amount)
    {
        EnsureDraft();

        if (_allocations.Any(x => x.SupplierBillId == supplierBillId))
            throw new InvalidOperationException(
                "This bill is already allocated to the payment.");

        _allocations.Add(
            new SupplierPaymentAllocation(supplierBillId, amount));
    }

    public void RemoveAllocation(Guid allocationId)
    {
        EnsureDraft();

        var allocation = _allocations.FirstOrDefault(
            x => x.Id == allocationId);

        if (allocation is null)
            throw new InvalidOperationException(
                "Payment allocation not found.");

        _allocations.Remove(allocation);
    }

    public void MarkAsPosted()
    {
        EnsureDraft();

        if (_allocations.Count == 0)
            throw new InvalidOperationException(
                "At least one bill allocation is required.");

        if (TotalAmount <= 0)
            throw new InvalidOperationException(
                "Payment amount must be greater than zero.");

        Status = SupplierPaymentStatus.Posted;
    }

    public void Void()
    {
        if (Status != SupplierPaymentStatus.Draft)
            throw new InvalidOperationException(
                "Only draft payments can be voided.");

        Status = SupplierPaymentStatus.Voided;
    }

    private void EnsureDraft()
    {
        if (Status != SupplierPaymentStatus.Draft)
            throw new InvalidOperationException(
                "Only draft payments can be modified.");
    }

    public void SetJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry has already been assigned to this payment.");

        JournalEntryId = journalEntryId;
    }

    public void MarkAsReversed(Guid reversalJournalEntryId)
    {
        if (Status != SupplierPaymentStatus.Posted)
            throw new InvalidOperationException(
                "Only posted payments can be reversed.");

        if (reversalJournalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Reversal journal entry ID is required.");

        if (JournalEntryId == reversalJournalEntryId)
            throw new InvalidOperationException(
                "The reversal journal cannot be the original journal.");

        if (ReversalJournalEntryId.HasValue)
            throw new InvalidOperationException(
                "This payment has already been reversed.");

        ReversalJournalEntryId = reversalJournalEntryId;
        ReversedAtUtc = DateTime.UtcNow;
        Status = SupplierPaymentStatus.Reversed;
    }
}
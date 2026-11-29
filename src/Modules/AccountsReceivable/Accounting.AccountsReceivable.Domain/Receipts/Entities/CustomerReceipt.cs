
using Accounting.AccountsReceivable.Domain.Receipts.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.AccountsReceivable.Domain.Receipts.Entities;

public sealed class CustomerReceipt : TenantEntity
{
    private readonly List<CustomerReceiptAllocation> _allocations = [];

    public Guid CompanyId { get; private set; }

    public Guid AccountingBookId { get; private set; }

    public Guid CustomerId { get; private set; }

    public string ReceiptNumber { get; private set; } = string.Empty;

    public DateOnly ReceiptDate { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public Guid BankAccountId { get; private set; }

    public CustomerReceiptMethod ReceiptMethod { get; private set; }

    public CustomerReceiptStatus Status { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public Guid? ReversalJournalEntryId { get; private set; }

    public DateTime? ReversedAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public IReadOnlyCollection<CustomerReceiptAllocation> Allocations =>
        _allocations.AsReadOnly();

    public decimal TotalAmount => _allocations.Sum(x => x.Amount);

    private CustomerReceipt()
    {
    }

    public CustomerReceipt(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid customerId,
        string receiptNumber,
        DateOnly receiptDate,
        string currencyCode,
        Guid bankAccountId,
        CustomerReceiptMethod receiptMethod)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required.");

        if (string.IsNullOrWhiteSpace(receiptNumber))
            throw new ArgumentException("Receipt number is required.");

        if (receiptNumber.Trim().Length > 50)
            throw new ArgumentException(
                "Receipt number cannot exceed 50 characters.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException(
                "Currency code must contain exactly three characters.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (!Enum.IsDefined(receiptMethod))
            throw new ArgumentException("Invalid receipt method.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        CustomerId = customerId;
        ReceiptNumber = receiptNumber.Trim();
        ReceiptDate = receiptDate;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        BankAccountId = bankAccountId;
        ReceiptMethod = receiptMethod;
        Status = CustomerReceiptStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddAllocation(CustomerReceiptAllocation allocation)
    {
        if (Status != CustomerReceiptStatus.Draft)
            throw new InvalidOperationException(
                "Only draft receipts can be modified.");

        ArgumentNullException.ThrowIfNull(allocation);

        if (_allocations.Any(x =>
                x.CustomerInvoiceId == allocation.CustomerInvoiceId))
            throw new InvalidOperationException(
                "An invoice can only be allocated once per receipt.");

        allocation.SetCustomerReceiptId(Id);
        _allocations.Add(allocation);
    }

    public void Post(Guid journalEntryId)
    {
        if (Status != CustomerReceiptStatus.Draft)
            throw new InvalidOperationException(
                "Only draft receipts can be posted.");

        if (_allocations.Count == 0 || TotalAmount <= 0)
            throw new InvalidOperationException(
                "A receipt must have at least one allocation.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        JournalEntryId = journalEntryId;
        Status = CustomerReceiptStatus.Posted;
    }

    public void Void()
    {
        if (Status != CustomerReceiptStatus.Draft)
            throw new InvalidOperationException(
                "Only draft receipts can be voided.");

        Status = CustomerReceiptStatus.Voided;
    }

    public void MarkAsReversed(Guid reversalJournalEntryId)
    {
        if (Status != CustomerReceiptStatus.Posted)
            throw new InvalidOperationException(
                "Only posted receipts can be reversed.");

        if (reversalJournalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Reversal journal entry ID is required.");

        if (reversalJournalEntryId == JournalEntryId)
            throw new InvalidOperationException(
                "Reversal journal entry must be different from the original.");

        ReversalJournalEntryId = reversalJournalEntryId;
        ReversedAtUtc = DateTime.UtcNow;
        Status = CustomerReceiptStatus.Reversed;
    }
}

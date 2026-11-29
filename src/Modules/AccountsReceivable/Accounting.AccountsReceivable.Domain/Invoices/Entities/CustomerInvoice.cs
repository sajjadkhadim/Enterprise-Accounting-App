
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.AccountsReceivable.Domain.Invoices.Entities;

public class CustomerInvoice : TenantEntity
{
    private readonly List<CustomerInvoiceLine> _lines = [];

    private CustomerInvoice()
    {
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid CustomerId { get; private set; }
    public string InvoiceNumber { get; private set; } = string.Empty;
    public string? CustomerReferenceNumber { get; private set; }
    public DateOnly InvoiceDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;
    public CustomerInvoiceStatus Status { get; private set; }
    public IReadOnlyCollection<CustomerInvoiceLine> Lines => _lines.AsReadOnly();
    public decimal Subtotal => _lines.Sum(x => x.Subtotal);
    public decimal TaxTotal => _lines.Sum(x => x.TaxAmount);
    public decimal TotalAmount => Subtotal + TaxTotal;
    public Guid? JournalEntryId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public CustomerInvoice(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid customerId,
        string invoiceNumber,
        string? customerReferenceNumber,
        DateOnly invoiceDate,
        DateOnly dueDate,
        string currencyCode)
        : base(tenantId)
    {

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer is required.");

        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("Invoice number is required.");

        if (dueDate < invoiceDate)
            throw new ArgumentException("Due date cannot be before invoice date.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid currency code is required.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        CustomerId = customerId;
        InvoiceNumber = invoiceNumber.Trim();
        CustomerReferenceNumber = customerReferenceNumber?.Trim();
        InvoiceDate = invoiceDate;
        DueDate = dueDate;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Status = CustomerInvoiceStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(CustomerInvoiceLine line)
    {
        EnsureDraft();

        ArgumentNullException.ThrowIfNull(line);

        line.SetCustomerInvoiceId(Id);
        _lines.Add(line);
    }

    public void RemoveLine(Guid lineId)
    {
        EnsureDraft();

        var line = _lines.FirstOrDefault(x => x.Id == lineId);

        if (line is null)
            throw new KeyNotFoundException("Invoice line not found.");

        _lines.Remove(line);
    }

    public void SubmitForApproval()
    {
        if (Status != CustomerInvoiceStatus.Draft)
            throw new InvalidOperationException(
                "Only draft invoices can be submitted.");

        if (_lines.Count == 0 || TotalAmount <= 0)
            throw new InvalidOperationException(
                "Invoice must contain lines and have a positive total.");

        Status = CustomerInvoiceStatus.PendingApproval;
    }

    public void Approve()
    {
        if (Status != CustomerInvoiceStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending invoices can be approved.");

        Status = CustomerInvoiceStatus.Approved;
    }

    public void Reject(string reason)
    {
        if (Status != CustomerInvoiceStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending invoices can be rejected.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required.");

        Status = CustomerInvoiceStatus.Rejected;
    }

    public void MarkAsPosted(Guid journalEntryId)
    {
        if (Status != CustomerInvoiceStatus.Approved)
            throw new InvalidOperationException(
                "Only approved invoices can be posted.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry is required.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "Invoice already has a journal entry.");

        JournalEntryId = journalEntryId;
        Status = CustomerInvoiceStatus.Posted;
    }

    public void SetJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry is required.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "Invoice already has a journal entry.");

        JournalEntryId = journalEntryId;
    }

    public void UpdatePaymentStatus(decimal outstandingBalance)
    {
        if (Status is not (
            CustomerInvoiceStatus.Posted or
            CustomerInvoiceStatus.PartiallyPaid or
            CustomerInvoiceStatus.Paid or
            CustomerInvoiceStatus.Overdue))
        {
            throw new InvalidOperationException(
                "Invoice payment status cannot be updated.");
        }

        if (outstandingBalance < 0)
            throw new ArgumentException(
                "Outstanding balance cannot be negative.");

        outstandingBalance = decimal.Round(outstandingBalance, 2);

        if (outstandingBalance == 0)
            Status = CustomerInvoiceStatus.Paid;
        else if (outstandingBalance >= TotalAmount)
            Status = CustomerInvoiceStatus.Posted;
        else
            Status = CustomerInvoiceStatus.PartiallyPaid;
    }

    public void MarkAsOverdue(DateOnly currentDate)
    {
        if (Status is not (
            CustomerInvoiceStatus.Posted or
            CustomerInvoiceStatus.PartiallyPaid))
            return;

        if (currentDate > DueDate)
            Status = CustomerInvoiceStatus.Overdue;
    }

    public void Void()
    {
        EnsureDraft();
        Status = CustomerInvoiceStatus.Voided;
    }

    private void EnsureDraft()
    {
        if (Status != CustomerInvoiceStatus.Draft)
            throw new InvalidOperationException(
                "Only draft invoices can be modified.");
    }
}


using Accounting.AccountsReceivable.Domain.CreditNotes.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.AccountsReceivable.Domain.CreditNotes.Entities;

public class CustomerCreditNote : TenantEntity
{
    private readonly List<CustomerCreditNoteLine> _lines = [];
    private readonly List<CustomerCreditNoteApplication> _applications = [];

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid CustomerId { get; private set; }

    public string CreditNoteNumber { get; private set; } = string.Empty;
    public string? CustomerReferenceNumber { get; private set; }

    public DateOnly CreditNoteDate { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public CustomerCreditNoteStatus Status { get; private set; }

    public IReadOnlyCollection<CustomerCreditNoteLine> Lines
        => _lines.AsReadOnly();

    public IReadOnlyCollection<CustomerCreditNoteApplication> Applications
        => _applications.AsReadOnly();

    public decimal Subtotal => _lines.Sum(x => x.Subtotal);
    public decimal TaxTotal => _lines.Sum(x => x.TaxAmount);
    public decimal TotalAmount => Subtotal + TaxTotal;

    public decimal AppliedAmount => _applications.Sum(x => x.Amount);
    public decimal UnappliedAmount => TotalAmount - AppliedAmount;

    public Guid? JournalEntryId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private CustomerCreditNote()
    {
    }

    public CustomerCreditNote(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid customerId,
        string creditNoteNumber,
        DateOnly creditNoteDate,
        string currencyCode,
        string? customerReferenceNumber = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required.");

        if (string.IsNullOrWhiteSpace(creditNoteNumber))
            throw new ArgumentException("Credit note number is required.");

        if (creditNoteNumber.Trim().Length > 50)
            throw new ArgumentException(
                "Credit note number cannot exceed 50 characters.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "A valid three-character currency code is required.");
        }

        if (customerReferenceNumber?.Trim().Length > 100)
            throw new ArgumentException(
                "Customer reference number cannot exceed 100 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        CustomerId = customerId;
        CreditNoteNumber = creditNoteNumber.Trim();
        CustomerReferenceNumber = customerReferenceNumber?.Trim();
        CreditNoteDate = creditNoteDate;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Status = CustomerCreditNoteStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(CustomerCreditNoteLine line)
    {
        if (Status != CustomerCreditNoteStatus.Draft)
            throw new InvalidOperationException(
                "Only draft credit notes can be modified.");

        ArgumentNullException.ThrowIfNull(line);

        line.SetCustomerCreditNoteId(Id);
        _lines.Add(line);
    }

    public void RemoveLine(Guid lineId)
    {
        if (Status != CustomerCreditNoteStatus.Draft)
            throw new InvalidOperationException(
                "Only draft credit notes can be modified.");

        var line = _lines.FirstOrDefault(x => x.Id == lineId);

        if (line is null)
            throw new InvalidOperationException(
                "Credit note line was not found.");

        _lines.Remove(line);
    }

    public void SubmitForApproval()
    {
        if (Status != CustomerCreditNoteStatus.Draft)
            throw new InvalidOperationException(
                "Only draft credit notes can be submitted.");

        if (_lines.Count == 0 || TotalAmount <= 0)
            throw new InvalidOperationException(
                "Credit note must contain lines and have a positive total.");

        Status = CustomerCreditNoteStatus.PendingApproval;
    }

    public void Approve()
    {
        if (Status != CustomerCreditNoteStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending credit notes can be approved.");

        Status = CustomerCreditNoteStatus.Approved;
    }

    public void Reject()
    {
        if (Status != CustomerCreditNoteStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending credit notes can be rejected.");

        Status = CustomerCreditNoteStatus.Rejected;
    }

    public void MarkAsPosted(Guid journalEntryId)
    {
        if (Status != CustomerCreditNoteStatus.Approved)
            throw new InvalidOperationException(
                "Only approved credit notes can be posted.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        JournalEntryId = journalEntryId;
        Status = CustomerCreditNoteStatus.Posted;
    }

    public void AddApplication(CustomerCreditNoteApplication application)
    {
        if (Status is not (
            CustomerCreditNoteStatus.Posted or
            CustomerCreditNoteStatus.PartiallyApplied))
        {
            throw new InvalidOperationException(
                "Only posted or partially applied credit notes can be applied.");
        }

        ArgumentNullException.ThrowIfNull(application);

        if (_lines.Count == 0 || TotalAmount <= 0)
            throw new InvalidOperationException(
                "Credit note has no valid amount.");

        if (_applications.Any(x => x.Id == application.Id))
            throw new InvalidOperationException(
                "This application already exists.");

        var alreadyApplied = AppliedAmount;

        if (alreadyApplied + application.Amount > TotalAmount)
            throw new InvalidOperationException(
                "Application amount exceeds the remaining credit note balance.");

        application.SetCustomerCreditNoteId(Id);
        _applications.Add(application);

        UpdateApplicationStatus(
            TotalAmount - alreadyApplied - application.Amount);
    }

    public void UpdateApplicationStatus(decimal unappliedAmount)
    {
        if (Status is not (
            CustomerCreditNoteStatus.Posted or
            CustomerCreditNoteStatus.PartiallyApplied or
            CustomerCreditNoteStatus.Applied))
        {
            throw new InvalidOperationException(
                "Credit note cannot be updated in its current status.");
        }

        if (unappliedAmount < 0 || unappliedAmount > TotalAmount)
            throw new ArgumentOutOfRangeException(nameof(unappliedAmount));

        Status = unappliedAmount == 0
            ? CustomerCreditNoteStatus.Applied
            : unappliedAmount < TotalAmount
                ? CustomerCreditNoteStatus.PartiallyApplied
                : CustomerCreditNoteStatus.Posted;
    }

    public void Void()
    {
        if (Status != CustomerCreditNoteStatus.Draft)
            throw new InvalidOperationException(
                "Only draft credit notes can be voided.");

        Status = CustomerCreditNoteStatus.Voided;
    }
}

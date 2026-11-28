
using Accounting.AccountsPayable.Domain.CreditNotes.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.AccountsPayable.Domain.CreditNotes.Entities;

public sealed class SupplierCreditNote : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public Guid AccountingBookId { get; private set; }

    public Guid SupplierId { get; private set; }

    public string CreditNoteNumber { get; private set; } = string.Empty;

    public string? SupplierReferenceNumber { get; private set; }

    public DateOnly CreditNoteDate { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public SupplierCreditNoteStatus Status { get; private set; }

    public ICollection<SupplierCreditNoteLine> Lines { get; private set; }
        = new List<SupplierCreditNoteLine>();

    public decimal Subtotal => Lines.Sum(x => x.Subtotal);

    public decimal TaxTotal => Lines.Sum(x => x.TaxAmount);

    public decimal TotalAmount => Subtotal + TaxTotal;

    public DateTime CreatedAtUtc { get; private set; }
    public Guid? JournalEntryId { get; private set; }
    private SupplierCreditNote()
    {
    }

    public SupplierCreditNote(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid supplierId,
        string creditNoteNumber,
        DateOnly creditNoteDate,
        string currencyCode,
        string? supplierReferenceNumber = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (supplierId == Guid.Empty)
            throw new ArgumentException("Supplier ID is required.");

        if (string.IsNullOrWhiteSpace(creditNoteNumber))
            throw new ArgumentException("Credit note number is required.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "Currency code must contain exactly three characters.");
        }

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        SupplierId = supplierId;
        CreditNoteNumber = creditNoteNumber.Trim();
        SupplierReferenceNumber = supplierReferenceNumber?.Trim();
        CreditNoteDate = creditNoteDate;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Status = SupplierCreditNoteStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(SupplierCreditNoteLine line)
    {
        EnsureDraft();

        ArgumentNullException.ThrowIfNull(line);

        line.SetSupplierCreditNoteId(Id);
        Lines.Add(line);
    }

    public void RemoveLine(Guid lineId)
    {
        EnsureDraft();

        var line = Lines.FirstOrDefault(x => x.Id == lineId);

        if (line is null)
            throw new InvalidOperationException(
                "Credit note line was not found.");

        Lines.Remove(line);
    }

    public void SubmitForApproval()
    {
        EnsureDraft();

        if (Lines.Count == 0)
            throw new InvalidOperationException(
                "A credit note must contain at least one line.");

        if (TotalAmount <= 0)
            throw new InvalidOperationException(
                "Credit note total must be greater than zero.");

        Status = SupplierCreditNoteStatus.PendingApproval;
    }

    public void Approve()
    {
        if (Status != SupplierCreditNoteStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending credit notes can be approved.");

        Status = SupplierCreditNoteStatus.Approved;
    }

    public void Reject()
    {
        if (Status != SupplierCreditNoteStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending credit notes can be rejected.");

        Status = SupplierCreditNoteStatus.Rejected;
    }

    public void MarkAsPosted()
    {
        if (Status != SupplierCreditNoteStatus.Approved)
            throw new InvalidOperationException(
                "Only approved credit notes can be posted.");

        Status = SupplierCreditNoteStatus.Posted;
    }

    public void UpdateApplicationStatus(decimal unappliedAmount)
    {
        if (Status is not (
            SupplierCreditNoteStatus.Posted or
            SupplierCreditNoteStatus.PartiallyApplied or
            SupplierCreditNoteStatus.Applied))
        {
            throw new InvalidOperationException(
                "Only posted credit notes can be applied.");
        }

        if (unappliedAmount < 0 || unappliedAmount > TotalAmount)
            throw new ArgumentOutOfRangeException(
                nameof(unappliedAmount));

        unappliedAmount = decimal.Round(unappliedAmount, 2);

        if (unappliedAmount == 0)
            Status = SupplierCreditNoteStatus.Applied;
        else if (unappliedAmount < TotalAmount)
            Status = SupplierCreditNoteStatus.PartiallyApplied;
        else
            Status = SupplierCreditNoteStatus.Posted;
    }

    public void Void()
    {
        if (Status != SupplierCreditNoteStatus.Draft)
            throw new InvalidOperationException(
                "Only draft credit notes can be voided.");

        Status = SupplierCreditNoteStatus.Voided;
    }

    private void EnsureDraft()
    {
        if (Status != SupplierCreditNoteStatus.Draft)
            throw new InvalidOperationException(
                "Only draft credit notes can be modified.");
    }

    public void SetJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry has already been assigned to this credit note.");

        JournalEntryId = journalEntryId;
    }
}

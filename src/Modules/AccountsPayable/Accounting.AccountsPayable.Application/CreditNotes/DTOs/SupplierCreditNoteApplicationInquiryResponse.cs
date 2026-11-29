namespace Accounting.AccountsPayable.Application.CreditNotes.DTOs;

public sealed class SupplierCreditNoteApplicationInquiryResponse
{
    public Guid CreditNoteId { get; set; }

    public string CreditNoteNumber { get; set; } = string.Empty;

    public decimal CreditNoteTotal { get; set; }

    public decimal TotalApplied { get; set; }

    public decimal UnappliedAmount { get; set; }

    public List<SupplierCreditNoteApplicationResponse> Applications { get; set; }
        = new();
}

namespace Accounting.AccountsPayable.Application.CreditNotes.DTOs;

public sealed class SupplierCreditNoteApplicationResponse
{
    public Guid Id { get; set; }

    public Guid SupplierCreditNoteId { get; set; }

    public Guid SupplierBillId { get; set; }

    public string BillNumber { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime AppliedAtUtc { get; set; }
}



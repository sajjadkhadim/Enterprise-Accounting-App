
namespace Accounting.AccountsPayable.Application.CreditNotes.DTOs;

public sealed class ApplySupplierCreditNoteRequest
{
    public List<SupplierCreditNoteBillApplicationRequest> Applications { get; set; }
        = new();
}

public sealed class SupplierCreditNoteBillApplicationRequest
{
    public Guid SupplierBillId { get; set; }

    public decimal Amount { get; set; }
}

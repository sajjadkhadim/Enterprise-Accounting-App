
using System.ComponentModel.DataAnnotations;

namespace Accounting.AccountsPayable.Application.CreditNotes.DTOs;

public sealed class CreateSupplierCreditNoteRequest
{
    [Required]
    public Guid AccountingBookId { get; set; }

    [Required]
    public Guid SupplierId { get; set; }

    [Required, MaxLength(50)]
    public string CreditNoteNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? SupplierReferenceNumber { get; set; }

    public DateOnly CreditNoteDate { get; set; }

    [Required, StringLength(3, MinimumLength = 3)]
    public string CurrencyCode { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public List<CreateSupplierCreditNoteLineRequest> Lines { get; set; } = new();
}

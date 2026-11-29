using System.ComponentModel.DataAnnotations;

namespace Accounting.AccountsReceivable.Application.Invoices.DTOs;

public class RejectCustomerInvoiceRequest
{
    [Required]
    [MaxLength(1000)]
    public string Reason { get; set; } = string.Empty;
}
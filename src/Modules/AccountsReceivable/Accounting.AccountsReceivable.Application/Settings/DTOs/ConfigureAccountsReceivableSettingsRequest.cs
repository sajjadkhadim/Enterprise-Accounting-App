
using System.ComponentModel.DataAnnotations;

namespace Accounting.AccountsReceivable.Application.Settings.DTOs;

public class ConfigureAccountsReceivableSettingsRequest
{
    [Required]
    public Guid AccountingBookId { get; set; }

    [Required]
    public Guid ReceivableControlAccountId { get; set; }

    public Guid? OutputVatAccountId { get; set; }
}

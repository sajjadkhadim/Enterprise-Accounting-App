
namespace Accounting.AccountsReceivable.Application.Settings.DTOs;

public class AccountsReceivableSettingsResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid AccountingBookId { get; set; }
    public Guid ReceivableControlAccountId { get; set; }
    public Guid? OutputVatAccountId { get; set; }
}

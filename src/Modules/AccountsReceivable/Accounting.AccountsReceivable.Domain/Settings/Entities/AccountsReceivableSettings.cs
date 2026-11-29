
using Accounting.Domain.Common.Entities;

namespace Accounting.AccountsReceivable.Domain.Settings.Entities;

public class AccountsReceivableSettings : TenantEntity
{
    private AccountsReceivableSettings()
    {
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid ReceivableControlAccountId { get; private set; }
    public Guid? OutputVatAccountId { get; private set; }

    public AccountsReceivableSettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid receivableControlAccountId,
        Guid? outputVatAccountId)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (receivableControlAccountId == Guid.Empty)
            throw new ArgumentException(
                "Receivable control account is required.");

        if (outputVatAccountId == Guid.Empty)
            throw new ArgumentException(
                "Output VAT account is invalid.");

        if (outputVatAccountId == receivableControlAccountId)
            throw new ArgumentException(
                "Receivable control and output VAT accounts must be different.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        ReceivableControlAccountId = receivableControlAccountId;
        OutputVatAccountId = outputVatAccountId;
    }

    public void UpdateAccounts(
        Guid receivableControlAccountId,
        Guid? outputVatAccountId)
    {
        if (receivableControlAccountId == Guid.Empty)
            throw new ArgumentException(
                "Receivable control account is required.");

        if (outputVatAccountId == Guid.Empty)
            throw new ArgumentException(
                "Output VAT account is invalid.");

        if (outputVatAccountId == receivableControlAccountId)
            throw new ArgumentException(
                "Receivable control and output VAT accounts must be different.");

        ReceivableControlAccountId = receivableControlAccountId;
        OutputVatAccountId = outputVatAccountId;
    }
}

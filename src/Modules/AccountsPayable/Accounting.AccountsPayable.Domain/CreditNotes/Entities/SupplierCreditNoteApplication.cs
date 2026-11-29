
using Accounting.Domain.Common.Entities;

namespace Accounting.AccountsPayable.Domain.CreditNotes.Entities;

public sealed class SupplierCreditNoteApplication : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public Guid SupplierCreditNoteId { get; private set; }

    public Guid SupplierBillId { get; private set; }

    public decimal Amount { get; private set; }

    public DateTime AppliedAtUtc { get; private set; }

    private SupplierCreditNoteApplication()
    {
    }

    public SupplierCreditNoteApplication(
        Guid tenantId,
        Guid companyId,
        Guid supplierCreditNoteId,
        Guid supplierBillId,
        decimal amount)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (supplierCreditNoteId == Guid.Empty)
            throw new ArgumentException("Credit note ID is required.");

        if (supplierBillId == Guid.Empty)
            throw new ArgumentException("Supplier bill ID is required.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Application amount must be greater than zero.");

        CompanyId = companyId;
        SupplierCreditNoteId = supplierCreditNoteId;
        SupplierBillId = supplierBillId;
        Amount = decimal.Round(amount, 2);
        AppliedAtUtc = DateTime.UtcNow;
    }
}

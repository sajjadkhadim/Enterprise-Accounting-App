namespace Accounting.AccountsPayable.Domain.Payments.Entities;

public class SupplierPaymentAllocation
{
    public Guid Id { get; private set; }

    public Guid SupplierBillId { get; private set; }

    public decimal Amount { get; private set; }

    private SupplierPaymentAllocation()
    {
    }

    public SupplierPaymentAllocation(
        Guid supplierBillId,
        decimal amount)
    {
        if (supplierBillId == Guid.Empty)
            throw new ArgumentException(
                "Supplier bill ID is required.");

        if (amount <= 0)
            throw new ArgumentException(
                "Allocation amount must be greater than zero.");

        Id = Guid.NewGuid();
        SupplierBillId = supplierBillId;
        Amount = decimal.Round(amount, 2);
    }
}
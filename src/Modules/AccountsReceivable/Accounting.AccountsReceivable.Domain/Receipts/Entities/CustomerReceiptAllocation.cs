
namespace Accounting.AccountsReceivable.Domain.Receipts.Entities;

public sealed class CustomerReceiptAllocation
{
    public Guid Id { get; private set; }

    public Guid CustomerReceiptId { get; private set; }

    public Guid CustomerInvoiceId { get; private set; }

    public decimal Amount { get; private set; }

    private CustomerReceiptAllocation()
    {
    }

    public CustomerReceiptAllocation(
        Guid customerInvoiceId,
        decimal amount)
    {
        if (customerInvoiceId == Guid.Empty)
            throw new ArgumentException(
                "Customer invoice ID is required.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Allocation amount must be greater than zero.");

        CustomerInvoiceId = customerInvoiceId;
        Amount = Math.Round(amount, 2);
    }

    internal void SetCustomerReceiptId(Guid customerReceiptId)
    {
        if (customerReceiptId == Guid.Empty)
            throw new ArgumentException(
                "Customer receipt ID is required.");

        CustomerReceiptId = customerReceiptId;
    }
}

namespace Accounting.AccountsPayable.Application.Payments.DTOs;

public class CreateSupplierPaymentRequest
{
    public Guid AccountingBookId { get; set; }

    public Guid SupplierId { get; set; }

    public string PaymentNumber { get; set; } = string.Empty;

    public DateOnly PaymentDate { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public Guid BankAccountId { get; set; }

    public int PaymentMethod { get; set; }

    public List<CreateSupplierPaymentAllocationRequest> Allocations { get; set; } = new();
}

public class CreateSupplierPaymentAllocationRequest
{
    public Guid SupplierBillId { get; set; }

    public decimal Amount { get; set; }
}
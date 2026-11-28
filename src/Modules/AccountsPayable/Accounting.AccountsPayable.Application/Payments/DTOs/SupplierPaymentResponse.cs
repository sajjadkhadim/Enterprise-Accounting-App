using Accounting.AccountsPayable.Domain.Payments.Entities;

namespace Accounting.AccountsPayable.Application.Payments.DTOs;

public class SupplierPaymentResponse
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public Guid AccountingBookId { get; set; }

    public Guid SupplierId { get; set; }

    public string PaymentNumber { get; set; } = string.Empty;

    public DateOnly PaymentDate { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public Guid BankAccountId { get; set; }

    public int PaymentMethod { get; set; }

    public int Status { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public List<SupplierPaymentAllocationResponse> Allocations { get; set; }
        = new();

    public static SupplierPaymentResponse FromEntity(SupplierPayment payment)
    {
        return new SupplierPaymentResponse
        {
            Id = payment.Id,
            CompanyId = payment.CompanyId,
            AccountingBookId = payment.AccountingBookId,
            SupplierId = payment.SupplierId,
            PaymentNumber = payment.PaymentNumber,
            PaymentDate = payment.PaymentDate,
            CurrencyCode = payment.CurrencyCode,
            BankAccountId = payment.BankAccountId,
            PaymentMethod = (int)payment.PaymentMethod,
            Status = (int)payment.Status,
            TotalAmount = payment.TotalAmount,
            CreatedAtUtc = payment.CreatedAtUtc,
            Allocations = payment.Allocations.Select(x =>
                new SupplierPaymentAllocationResponse
                {
                    Id = x.Id,
                    SupplierBillId = x.SupplierBillId,
                    Amount = x.Amount
                }).ToList()
        };
    }
}

public class SupplierPaymentAllocationResponse
{
    public Guid Id { get; set; }

    public Guid SupplierBillId { get; set; }

    public decimal Amount { get; set; }
}
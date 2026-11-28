
using Accounting.AccountsPayable.Domain.Payments.Entities;
using Accounting.AccountsPayable.Domain.Payments.Enums;

namespace Accounting.AccountsPayable.Domain.Payments.Interfaces;

public interface ISupplierPaymentRepository
{
    Task<SupplierPayment?> GetByIdAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<SupplierPayment?> GetForUpdateAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string paymentNumber,
        CancellationToken cancellationToken = default);

    Task<bool> SupplierExistsAsync(
        Guid supplierId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> BankAccountIsValidAsync(
        Guid accountId,
        Guid tenantId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<decimal> GetBillOutstandingBalanceAsync(
        Guid billId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> BillIsValidForPaymentAsync(
        Guid billId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid supplierId,
        string currencyCode,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<SupplierPayment> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? paymentNumber,
        Guid? supplierId,
        SupplierPaymentStatus? status,
        DateOnly? fromDate,
        DateOnly? toDate,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        SupplierPayment payment,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

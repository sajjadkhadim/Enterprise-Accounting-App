
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Entities;

namespace Accounting.AccountsReceivable.Domain.Receipts.Interfaces;

public interface ICustomerReceiptRepository
{
    Task<CustomerReceipt?> GetByIdAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<CustomerReceipt?> GetForUpdateAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<CustomerInvoice?> GetInvoiceForUpdateAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);
        
    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string receiptNumber,
        CancellationToken cancellationToken = default);

    Task<bool> CustomerExistsAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> BankAccountIsValidAsync(
        Guid bankAccountId,
        Guid tenantId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<bool> InvoiceIsValidForReceiptAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid customerId,
        string currencyCode,
        CancellationToken cancellationToken = default);

    Task<decimal> GetInvoiceOutstandingBalanceAsync(
        Guid invoiceId,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        CustomerReceipt receipt,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

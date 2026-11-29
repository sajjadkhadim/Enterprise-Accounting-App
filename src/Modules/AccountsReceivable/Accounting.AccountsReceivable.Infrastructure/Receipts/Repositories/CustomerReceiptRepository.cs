
using Accounting.AccountsReceivable.Domain.Customers.Entities;
using Accounting.AccountsReceivable.Domain.Customers.Enums;
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Interfaces;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsReceivable.Infrastructure.Receipts.Repositories;

public sealed class CustomerReceiptRepository : ICustomerReceiptRepository
{
    private readonly AppDbContext _context;

    public CustomerReceiptRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerReceipt?> GetByIdAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerReceipt>()
            .AsNoTracking()
            .Include(x => x.Allocations)
            .FirstOrDefaultAsync(
                x => x.Id == receiptId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<CustomerReceipt?> GetForUpdateAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerReceipt>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM customer_receipts
                WHERE id = {receiptId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .Include(x => x.Allocations)
            .AsTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }


    public async Task<CustomerInvoice?> GetInvoiceForUpdateAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerInvoice>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM customer_invoices
                WHERE id = {invoiceId}
                    AND tenant_id = {tenantId}
                    AND company_id = {companyId}
                FOR UPDATE
                """)
            .Include(x => x.Lines)
            .AsTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string receiptNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerReceipt>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.ReceiptNumber == receiptNumber,
                cancellationToken);
    }

    public async Task<bool> CustomerExistsAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<Customer>()
            .AnyAsync(
                x => x.Id == customerId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.Status == CustomerStatus.Active,
                cancellationToken);
    }

    public async Task<bool> BankAccountIsValidAsync(
        Guid bankAccountId,
        Guid tenantId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await (
            from account in _context.Set<Account>()
            join chart in _context.Set<ChartOfAccounts>()
                on account.ChartOfAccountsId equals chart.Id
            where account.Id == bankAccountId &&
                  account.TenantId == tenantId &&
                  chart.TenantId == tenantId &&
                  chart.AccountingBookId == accountingBookId &&
                  account.IsActive &&
                  account.IsPostingAllowed &&
                  account.AccountType == AccountType.Asset
            select account.Id
        ).AnyAsync(cancellationToken);
    }

    public async Task<bool> InvoiceIsValidForReceiptAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid customerId,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerInvoice>()
            .AnyAsync(
                x => x.Id == invoiceId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.CustomerId == customerId &&
                     x.CurrencyCode == currencyCode &&
                     (x.Status == CustomerInvoiceStatus.Posted ||
                      x.Status == CustomerInvoiceStatus.PartiallyPaid ||
                      x.Status == CustomerInvoiceStatus.Overdue),
                cancellationToken);
    }

    public async Task<decimal> GetInvoiceOutstandingBalanceAsync(
        Guid invoiceId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _context.Set<CustomerInvoice>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.Id == invoiceId &&
                     x.TenantId == tenantId,
                cancellationToken);

        if (invoice is null)
            return 0m;

        var invoiceTotal = invoice.Lines.Sum(x => x.Total);

        var allocatedAmount = await (
            from allocation in _context.Set<CustomerReceiptAllocation>()
            join receipt in _context.Set<CustomerReceipt>()
                on allocation.CustomerReceiptId equals receipt.Id
            where allocation.CustomerInvoiceId == invoiceId &&
                  receipt.TenantId == tenantId &&
                  receipt.Status == CustomerReceiptStatus.Posted
            select (decimal?)allocation.Amount
        ).SumAsync(cancellationToken) ?? 0m;

        return Math.Max(
            0m,
            Math.Round(invoiceTotal - allocatedAmount, 2));
    }

    public async Task AddAsync(
        CustomerReceipt receipt,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<CustomerReceipt>()
            .AddAsync(receipt, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

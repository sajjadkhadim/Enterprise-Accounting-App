using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Accounting.AccountsReceivable.Domain.CreditNotes.Enums;
using Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsReceivable.Domain.Customers.Entities;
using Accounting.AccountsReceivable.Domain.Customers.Enums;
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Enums;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsReceivable.Infrastructure.CreditNotes.Repositories;

public class CustomerCreditNoteRepository : ICustomerCreditNoteRepository
{
    private readonly AppDbContext _context;

    public CustomerCreditNoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerCreditNote?> GetByIdAsync(
        Guid id,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerCreditNote>()
            .Include(x => x.Lines)
            .Include(x => x.Applications)
            .FirstOrDefaultAsync(
                x => x.Id == id &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<CustomerCreditNote?> GetForUpdateAsync(
        Guid id,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var creditNotes = await _context.Set<CustomerCreditNote>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM customer_credit_notes
                WHERE id = {id}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        var creditNote = creditNotes.FirstOrDefault();

        if (creditNote is null)
            return null;

        await _context.Entry(creditNote)
            .Collection(x => x.Lines)
            .LoadAsync(cancellationToken);

        await _context.Entry(creditNote)
            .Collection(x => x.Applications)
            .LoadAsync(cancellationToken);

        return creditNote;
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string creditNoteNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerCreditNote>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.CreditNoteNumber == creditNoteNumber,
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

    public async Task<bool> AccountsAreValidAsync(
        IEnumerable<Guid> accountIds,
        Guid tenantId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var ids = accountIds.Distinct().ToList();

        if (ids.Count == 0)
            return false;

        var validCount = await (
            from account in _context.Set<Accounting.Domain.ChartOfAccounts.Entities.Account>()
            join chart in _context.Set<Accounting.Domain.ChartOfAccounts.Entities.ChartOfAccounts>()
                on account.ChartOfAccountsId equals chart.Id
            join book in _context.Set<Accounting.Domain.GeneralLedger.Entities.AccountingBook>()
                on chart.AccountingBookId equals book.Id
            where ids.Contains(account.Id) &&
                  account.TenantId == tenantId &&
                  account.IsActive &&
                  account.IsPostingAllowed &&
                  chart.TenantId == tenantId &&
                  chart.AccountingBookId == accountingBookId &&
                  book.TenantId == tenantId
            select account.Id
        ).Distinct().CountAsync(cancellationToken);

        return validCount == ids.Count;
    }

    public async Task<CustomerInvoice?> GetInvoiceForUpdateAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var invoices = await _context.Set<CustomerInvoice>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM customer_invoices
                WHERE id = {invoiceId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        var invoice = invoices.FirstOrDefault();

        if (invoice is null)
            return null;

        await _context.Entry(invoice)
            .Collection(x => x.Lines)
            .LoadAsync(cancellationToken);

        return invoice;
    }

    public async Task<decimal> GetInvoiceOutstandingBalanceAsync(
        Guid invoiceId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _context.Set<CustomerInvoice>()
            .FirstOrDefaultAsync(
                x => x.Id == invoiceId && x.TenantId == tenantId,
                cancellationToken);

        if (invoice is null)
            throw new InvalidOperationException("Customer invoice was not found.");

        var receiptAllocations = await (
            from allocation in _context.Set<CustomerReceiptAllocation>()
            join receipt in _context.Set<CustomerReceipt>()
                on allocation.CustomerReceiptId equals receipt.Id
            where allocation.CustomerInvoiceId == invoiceId &&
                  receipt.TenantId == tenantId &&
                  receipt.Status == CustomerReceiptStatus.Posted
            select (decimal?)allocation.Amount
        ).SumAsync(cancellationToken) ?? 0m;

        var creditNoteApplications = await (
            from application in _context.Set<CustomerCreditNoteApplication>()
            join creditNote in _context.Set<CustomerCreditNote>()
                on application.CustomerCreditNoteId equals creditNote.Id
            where application.CustomerInvoiceId == invoiceId &&
                  creditNote.TenantId == tenantId &&
                  creditNote.Status != CustomerCreditNoteStatus.Voided
            select (decimal?)application.Amount
        ).SumAsync(cancellationToken) ?? 0m;

        return Math.Max(
            0m,
            invoice.TotalAmount - receiptAllocations - creditNoteApplications);
    }

    public async Task AddAsync(
        CustomerCreditNote creditNote,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<CustomerCreditNote>()
            .AddAsync(creditNote, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsReceivable.Domain.CreditNotes.Enums;
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsReceivable.Infrastructure.CreditNotes.Repositories;

public class CustomerCreditNoteApplicationRepository
    : ICustomerCreditNoteApplicationRepository
{
    private readonly AppDbContext _context;

    public CustomerCreditNoteApplicationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> InvoiceIsValidForApplicationAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        Guid customerId,
        Guid accountingBookId,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerInvoice>()
            .AnyAsync(
                x => x.Id == invoiceId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.CustomerId == customerId &&
                     x.AccountingBookId == accountingBookId &&
                     x.CurrencyCode == currencyCode &&
                     (x.Status == CustomerInvoiceStatus.Posted ||
                      x.Status == CustomerInvoiceStatus.PartiallyPaid ||
                      x.Status == CustomerInvoiceStatus.Overdue),
                cancellationToken);
    }

    public async Task<decimal> GetCreditNoteUnappliedBalanceAsync(
        Guid creditNoteId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var creditNote = await _context.Set<CustomerCreditNote>()
            .Include(x => x.Applications)
            .FirstOrDefaultAsync(
                x => x.Id == creditNoteId &&
                     x.TenantId == tenantId,
                cancellationToken);

        if (creditNote is null)
            throw new InvalidOperationException(
                "Customer credit note was not found.");

        return creditNote.TotalAmount - creditNote.Applications.Sum(x => x.Amount);
    }

    public async Task AddAsync(
        CustomerCreditNoteApplication application,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<CustomerCreditNoteApplication>()
            .AddAsync(application, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
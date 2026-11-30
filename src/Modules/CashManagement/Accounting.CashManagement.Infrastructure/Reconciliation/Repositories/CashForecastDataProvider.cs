
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Entities;
using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Accounting.AccountsPayable.Domain.Bills.Entities;
using Accounting.AccountsPayable.Domain.Payments.Entities;
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;
using Accounting.CashManagement.Application.Reconciliation.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Reconciliation.Repositories;

public sealed class CashForecastDataProvider : ICashForecastDataProvider
{
    private readonly AppDbContext _context;

    public CashForecastDataProvider(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CashForecastSource>> GetOutstandingReceivablesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CancellationToken cancellationToken = default)
    {
        var invoiceEntities = await _context.Set<CustomerInvoice>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                ((int)x.Status == 4 ||
                 (int)x.Status == 5 ||
                 (int)x.Status == 7) &&
                x.DueDate <= forecastEndDate)
            .ToListAsync(cancellationToken);

        var invoices = invoiceEntities
            .Select(x => new
            {
                x.Id,
                x.InvoiceNumber,
                x.CustomerReferenceNumber,
                x.DueDate,
                x.CurrencyCode,
                TotalAmount = x.TotalAmount
            })
            .ToList();

        var invoiceIds = invoices.Select(x => x.Id).ToList();

        if (invoiceIds.Count == 0)
            return [];

        var receipts = await (
            from allocation in _context.Set<CustomerReceiptAllocation>()
            join receipt in _context.Set<CustomerReceipt>()
                on allocation.CustomerReceiptId equals receipt.Id
            where invoiceIds.Contains(allocation.CustomerInvoiceId) &&
                  receipt.TenantId == tenantId &&
                  receipt.CompanyId == companyId &&
                  receipt.AccountingBookId == accountingBookId &&
                  (int)receipt.Status == 2
            group allocation by allocation.CustomerInvoiceId
            into grouped
            select new
            {
                InvoiceId = grouped.Key,
                Amount = grouped.Sum(x => x.Amount)
            })
            .ToDictionaryAsync(
                x => x.InvoiceId,
                x => x.Amount,
                cancellationToken);

        var creditApplications = await (
            from application in _context.Set<CustomerCreditNoteApplication>()
            join creditNote in _context.Set<CustomerCreditNote>()
                on application.CustomerCreditNoteId equals creditNote.Id
            where invoiceIds.Contains(application.CustomerInvoiceId) &&
                  creditNote.TenantId == tenantId &&
                  creditNote.CompanyId == companyId &&
                  creditNote.AccountingBookId == accountingBookId &&
                  (int)creditNote.Status != 8
            group application by application.CustomerInvoiceId
            into grouped
            select new
            {
                InvoiceId = grouped.Key,
                Amount = grouped.Sum(x => x.Amount)
            })
            .ToDictionaryAsync(
                x => x.InvoiceId,
                x => x.Amount,
                cancellationToken);

        return invoices
            .Select(invoice =>
            {
                receipts.TryGetValue(invoice.Id, out var received);
                creditApplications.TryGetValue(invoice.Id, out var credited);

                var outstanding = Math.Max(
                    0m,
                    invoice.TotalAmount - received - credited);

                return new CashForecastSource(
                    invoice.Id,
                    invoice.CustomerReferenceNumber ?? invoice.InvoiceNumber,
                    invoice.InvoiceNumber,
                    invoice.DueDate,
                    outstanding,
                    invoice.CurrencyCode);
            })
            .Where(x => x.OutstandingAmount > 0)
            .ToList();
    }

    public async Task<IReadOnlyList<CashForecastSource>> GetOutstandingPayablesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CancellationToken cancellationToken = default)
    {
        var billEntities = await _context.Set<SupplierBill>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                ((int)x.Status == 4 ||
                 (int)x.Status == 5) &&
                x.DueDate <= forecastEndDate)
            .ToListAsync(cancellationToken);

        var bills = billEntities
            .Select(x => new
            {
                x.Id,
                x.BillNumber,
                x.SupplierInvoiceNumber,
                x.DueDate,
                x.CurrencyCode,
                TotalAmount = x.TotalAmount
            })
            .ToList();

        var billIds = bills.Select(x => x.Id).ToList();

        if (billIds.Count == 0)
            return [];

        var payments = await _context.Set<SupplierPayment>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(payment =>
                payment.TenantId == tenantId &&
                payment.CompanyId == companyId &&
                payment.AccountingBookId == accountingBookId &&
                (int)payment.Status == 2)
            .SelectMany(payment => payment.Allocations)
            .Where(allocation =>
                billIds.Contains(allocation.SupplierBillId))
            .GroupBy(allocation => allocation.SupplierBillId)
            .Select(grouped => new
            {
                BillId = grouped.Key,
                Amount = grouped.Sum(x => x.Amount)
            })
            .ToDictionaryAsync(
                x => x.BillId,
                x => x.Amount,
                cancellationToken);

        var creditApplications = await _context.Set<SupplierCreditNoteApplication>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                billIds.Contains(x.SupplierBillId))
            .GroupBy(x => x.SupplierBillId)
            .Select(grouped => new
            {
                BillId = grouped.Key,
                Amount = grouped.Sum(x => x.Amount)
            })
            .ToDictionaryAsync(
                x => x.BillId,
                x => x.Amount,
                cancellationToken);

        return bills
            .Select(bill =>
            {
                payments.TryGetValue(bill.Id, out var paid);
                creditApplications.TryGetValue(bill.Id, out var credited);

                var outstanding = Math.Max(
                    0m,
                    bill.TotalAmount - paid - credited);

                return new CashForecastSource(
                    bill.Id,
                    bill.SupplierInvoiceNumber ?? bill.BillNumber,
                    bill.BillNumber,
                    bill.DueDate,
                    outstanding,
                    bill.CurrencyCode);
            })
            .Where(x => x.OutstandingAmount > 0)
            .ToList();
    }
}


using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Accounting.AccountsReceivable.Domain.CreditNotes.Enums;
using Accounting.AccountsReceivable.Domain.Customers.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Enums;
using Accounting.AccountsReceivable.Domain.Reports.Interfaces;
using Accounting.AccountsReceivable.Domain.Reports.Models;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsReceivable.Infrastructure.Reports.Repositories;

public sealed class AccountsReceivableReportRepository
    : IAccountsReceivableReportRepository
{
    private readonly AppDbContext _context;

    public AccountsReceivableReportRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CustomerAgingData>> GetCustomerAgingAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        Guid? customerId = null,
        CancellationToken cancellationToken = default)
    {
        var invoices = await _context.Set<CustomerInvoice>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.JournalEntryId != null &&
                (customerId == null || x.CustomerId == customerId) &&
                (x.Status == CustomerInvoiceStatus.Posted ||
                 x.Status == CustomerInvoiceStatus.PartiallyPaid ||
                 x.Status == CustomerInvoiceStatus.Paid ||
                 x.Status == CustomerInvoiceStatus.Overdue))
            .ToListAsync(cancellationToken);

        if (invoices.Count == 0)
            return [];

        var receipts = await _context.Set<CustomerReceipt>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Allocations)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.JournalEntryId != null &&
                (customerId == null || x.CustomerId == customerId) &&
                (x.Status == CustomerReceiptStatus.Posted ||
                 x.Status == CustomerReceiptStatus.Reversed))
            .ToListAsync(cancellationToken);

        var creditNotes = await _context.Set<CustomerCreditNote>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Include(x => x.Applications)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.JournalEntryId != null &&
                (customerId == null || x.CustomerId == customerId) &&
                (x.Status == CustomerCreditNoteStatus.Posted ||
                 x.Status == CustomerCreditNoteStatus.PartiallyApplied ||
                 x.Status == CustomerCreditNoteStatus.Applied))
            .ToListAsync(cancellationToken);

        var journalIds = invoices
            .Where(x => x.JournalEntryId.HasValue)
            .Select(x => x.JournalEntryId!.Value)
            .Concat(receipts
                .Where(x => x.JournalEntryId.HasValue)
                .Select(x => x.JournalEntryId!.Value))
            .Concat(receipts
                .Where(x => x.ReversalJournalEntryId.HasValue)
                .Select(x => x.ReversalJournalEntryId!.Value))
            .Concat(creditNotes
                .Where(x => x.JournalEntryId.HasValue)
                .Select(x => x.JournalEntryId!.Value))
            .Distinct()
            .ToList();

        var journals = await _context.Set<JournalEntry>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                journalIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        var journalLookup = journals.ToDictionary(x => x.Id);

        var effectiveReceipts = receipts
            .Where(receipt =>
            {
                if (!receipt.JournalEntryId.HasValue ||
                    !journalLookup.TryGetValue(
                        receipt.JournalEntryId.Value,
                        out var originalJournal))
                    return false;

                if (originalJournal.JournalDate > asOfDate)
                    return false;

                if (!receipt.ReversalJournalEntryId.HasValue)
                    return true;

                return journalLookup.TryGetValue(
                           receipt.ReversalJournalEntryId.Value,
                           out var reversalJournal) &&
                       reversalJournal.JournalDate > asOfDate;
            })
            .ToList();

        var receiptAllocations = effectiveReceipts
            .SelectMany(x => x.Allocations)
            .GroupBy(x => x.CustomerInvoiceId)
            .ToDictionary(
                x => x.Key,
                x => x.Sum(a => a.Amount));

        var effectiveCreditNotes = creditNotes
            .Where(note =>
                note.JournalEntryId.HasValue &&
                journalLookup.TryGetValue(
                    note.JournalEntryId.Value,
                    out var journal) &&
                journal.JournalDate <= asOfDate)
            .ToList();

        var creditApplications = effectiveCreditNotes
            .SelectMany(x => x.Applications)
            .Where(x =>
                DateOnly.FromDateTime(x.AppliedAtUtc) <= asOfDate)
            .GroupBy(x => x.CustomerInvoiceId)
            .ToDictionary(
                x => x.Key,
                x => x.Sum(a => a.Amount));

        var customerIds = invoices
            .Select(x => x.CustomerId)
            .Distinct()
            .ToList();

        var customers = await _context.Set<Customer>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                customerIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var results = new Dictionary<Guid, AgingAccumulator>();

        foreach (var invoice in invoices)
        {
            if (!invoice.JournalEntryId.HasValue ||
                !journalLookup.TryGetValue(
                    invoice.JournalEntryId.Value,
                    out var invoiceJournal) ||
                invoiceJournal.JournalDate > asOfDate)
                continue;

            var received = receiptAllocations.GetValueOrDefault(
                invoice.Id);

            var credited = creditApplications.GetValueOrDefault(
                invoice.Id);

            var outstanding = decimal.Round(
                invoice.TotalAmount - received - credited,
                2);

            if (outstanding <= 0)
                continue;

            if (!customers.TryGetValue(
                    invoice.CustomerId,
                    out var customer))
                continue;

            if (!results.TryGetValue(
                    customer.Id,
                    out var accumulator))
            {
                accumulator = new AgingAccumulator(
                    customer.Id,
                    customer.CustomerCode,
                    customer.Name);

                results.Add(customer.Id, accumulator);
            }

            var daysOverdue = asOfDate.DayNumber -
                              invoice.DueDate.DayNumber;

            if (daysOverdue <= 0)
                accumulator.Current += outstanding;
            else if (daysOverdue <= 30)
                accumulator.Days1To30 += outstanding;
            else if (daysOverdue <= 60)
                accumulator.Days31To60 += outstanding;
            else if (daysOverdue <= 90)
                accumulator.Days61To90 += outstanding;
            else
                accumulator.DaysOver90 += outstanding;
        }

        return results.Values
            .Select(x => new CustomerAgingData(
                x.CustomerId,
                x.CustomerCode,
                x.CustomerName,
                decimal.Round(x.Current, 2),
                decimal.Round(x.Days1To30, 2),
                decimal.Round(x.Days31To60, 2),
                decimal.Round(x.Days61To90, 2),
                decimal.Round(x.DaysOver90, 2)))
            .OrderBy(x => x.CustomerCode)
            .ToList();
    }

    public async Task<IReadOnlyList<CustomerStatementTransaction>>
        GetCustomerStatementTransactionsAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid customerId,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException(
                "From date cannot be after to date.");

        var invoices = await _context.Set<CustomerInvoice>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.CustomerId == customerId &&
                x.JournalEntryId != null &&
                (x.Status == CustomerInvoiceStatus.Posted ||
                 x.Status == CustomerInvoiceStatus.PartiallyPaid ||
                 x.Status == CustomerInvoiceStatus.Paid ||
                 x.Status == CustomerInvoiceStatus.Overdue))
            .ToListAsync(cancellationToken);

        var receipts = await _context.Set<CustomerReceipt>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Allocations)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.CustomerId == customerId &&
                x.JournalEntryId != null &&
                (x.Status == CustomerReceiptStatus.Posted ||
                 x.Status == CustomerReceiptStatus.Reversed))
            .ToListAsync(cancellationToken);

        var creditNotes = await _context.Set<CustomerCreditNote>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Include(x => x.Applications)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.CustomerId == customerId &&
                x.JournalEntryId != null &&
                (x.Status == CustomerCreditNoteStatus.Posted ||
                 x.Status == CustomerCreditNoteStatus.PartiallyApplied ||
                 x.Status == CustomerCreditNoteStatus.Applied))
            .ToListAsync(cancellationToken);

        var journalIds = invoices
            .Where(x => x.JournalEntryId.HasValue)
            .Select(x => x.JournalEntryId!.Value)
            .Concat(receipts
                .Where(x => x.JournalEntryId.HasValue)
                .Select(x => x.JournalEntryId!.Value))
            .Concat(receipts
                .Where(x => x.ReversalJournalEntryId.HasValue)
                .Select(x => x.ReversalJournalEntryId!.Value))
            .Concat(creditNotes
                .Where(x => x.JournalEntryId.HasValue)
                .Select(x => x.JournalEntryId!.Value))
            .Distinct()
            .ToList();

        var journals = await _context.Set<JournalEntry>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                journalIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        var journalLookup = journals.ToDictionary(x => x.Id);

        var invoiceLookup = invoices.ToDictionary(
            x => x.Id,
            x => x.InvoiceNumber);

        var transactions =
            new List<CustomerStatementTransaction>();

        foreach (var invoice in invoices)
        {
            if (!invoice.JournalEntryId.HasValue ||
                !journalLookup.TryGetValue(
                    invoice.JournalEntryId.Value,
                    out var journal))
                continue;

            if (journal.Status is not (
                    JournalStatus.Posted or JournalStatus.Reversed))
                continue;

            if (journal.JournalDate < fromDate ||
                journal.JournalDate > toDate)
                continue;

            transactions.Add(new CustomerStatementTransaction(
                invoice.Id,
                journal.JournalDate,
                invoice.InvoiceNumber,
                $"Customer invoice {invoice.InvoiceNumber}",
                "Invoice",
                invoice.TotalAmount,
                0));
        }

        foreach (var receipt in receipts)
        {
            if (!receipt.JournalEntryId.HasValue ||
                !journalLookup.TryGetValue(
                    receipt.JournalEntryId.Value,
                    out var originalJournal))
                continue;

            if (originalJournal.JournalDate >= fromDate &&
                originalJournal.JournalDate <= toDate)
            {
                transactions.Add(new CustomerStatementTransaction(
                    receipt.Id,
                    originalJournal.JournalDate,
                    receipt.ReceiptNumber,
                    $"Customer receipt {receipt.ReceiptNumber}",
                    "Receipt",
                    0,
                    receipt.TotalAmount));
            }

            if (receipt.ReversalJournalEntryId.HasValue &&
                journalLookup.TryGetValue(
                    receipt.ReversalJournalEntryId.Value,
                    out var reversalJournal) &&
                reversalJournal.JournalDate >= fromDate &&
                reversalJournal.JournalDate <= toDate)
            {
                transactions.Add(new CustomerStatementTransaction(
                    receipt.ReversalJournalEntryId.Value,
                    reversalJournal.JournalDate,
                    receipt.ReceiptNumber,
                    $"Reversal of receipt {receipt.ReceiptNumber}",
                    "Receipt Reversal",
                    receipt.TotalAmount,
                    0));
            }
        }

        foreach (var creditNote in creditNotes)
        {
            if (!creditNote.JournalEntryId.HasValue ||
                !journalLookup.TryGetValue(
                    creditNote.JournalEntryId.Value,
                    out var journal))
                continue;

            if (journal.Status is not (
                    JournalStatus.Posted or JournalStatus.Reversed))
                continue;

            if (journal.JournalDate < fromDate ||
                journal.JournalDate > toDate)
                continue;

            transactions.Add(new CustomerStatementTransaction(
                creditNote.Id,
                journal.JournalDate,
                creditNote.CreditNoteNumber,
                $"Customer credit note {creditNote.CreditNoteNumber}",
                "Credit Note",
                0,
                creditNote.TotalAmount));
        }

        foreach (var creditNote in creditNotes)
        {
            foreach (var application in creditNote.Applications)
            {
                var applicationDate =
                    DateOnly.FromDateTime(application.AppliedAtUtc);

                if (applicationDate < fromDate ||
                    applicationDate > toDate)
                    continue;

                var invoiceNumber = invoiceLookup.GetValueOrDefault(
                    application.CustomerInvoiceId,
                    application.CustomerInvoiceId.ToString());

                transactions.Add(new CustomerStatementTransaction(
                    application.Id,
                    applicationDate,
                    creditNote.CreditNoteNumber,
                    $"Credit note {creditNote.CreditNoteNumber} applied to invoice {invoiceNumber}",
                    "Credit Note Application",
                    0,
                    0));
            }
        }

        return transactions
            .OrderBy(x => x.TransactionDate)
            .ThenBy(x => x.TransactionId)
            .ToList();
    }

    private sealed class AgingAccumulator
    {
        public Guid CustomerId { get; }
        public string CustomerCode { get; }
        public string CustomerName { get; }

        public decimal Current { get; set; }
        public decimal Days1To30 { get; set; }
        public decimal Days31To60 { get; set; }
        public decimal Days61To90 { get; set; }
        public decimal DaysOver90 { get; set; }

        public AgingAccumulator(
            Guid customerId,
            string customerCode,
            string customerName)
        {
            CustomerId = customerId;
            CustomerCode = customerCode;
            CustomerName = customerName;
        }
    }
}

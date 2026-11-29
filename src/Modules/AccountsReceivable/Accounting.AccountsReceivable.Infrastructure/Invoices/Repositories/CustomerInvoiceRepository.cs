
using Accounting.AccountsReceivable.Domain.Customers.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.AccountsReceivable.Domain.Invoices.Interfaces;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsReceivable.Infrastructure.Invoices.Repositories;

public sealed class CustomerInvoiceRepository : ICustomerInvoiceRepository
{
    private readonly AppDbContext _context;

    public CustomerInvoiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerInvoice?> GetByIdAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustomerInvoice>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x =>
                x.Id == invoiceId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<CustomerInvoice?> GetForUpdateAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _context.Set<CustomerInvoice>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM customer_invoices
                WHERE id = {invoiceId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .AsTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (invoice is not null)
        {
            await _context.Entry(invoice)
                .Collection(x => x.Lines)
                .LoadAsync(cancellationToken);
        }

        return invoice;
    }

    public Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string invoiceNumber,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<CustomerInvoice>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.InvoiceNumber == invoiceNumber,
                cancellationToken);
    }

    public Task<bool> CustomerIsValidAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<Customer>()
            .AnyAsync(x =>
                x.Id == customerId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.Status == Domain.Customers.Enums.CustomerStatus.Active,
                cancellationToken);
    }

    public Task<bool> AccountingBookIsValidAsync(
        Guid accountingBookId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<AccountingBook>()
            .AnyAsync(x =>
                x.Id == accountingBookId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<bool> AccountsBelongToAccountingBookAsync(
        IEnumerable<Guid> accountIds,
        Guid tenantId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var ids = accountIds.Distinct().ToList();

        if (ids.Count == 0)
            return false;

        var validIds = await (
            from account in _context.Set<Account>()
            join chart in _context.Set<ChartOfAccounts>()
                on account.ChartOfAccountsId equals chart.Id
            where ids.Contains(account.Id) &&
                  account.TenantId == tenantId &&
                  chart.TenantId == tenantId &&
                  chart.AccountingBookId == accountingBookId &&
                  account.IsActive &&
                  account.IsPostingAllowed
            select account.Id
        ).Distinct().ToListAsync(cancellationToken);

        return validIds.Count == ids.Count;
    }
    public async Task<bool> AccountsAreValidAsync(
        IEnumerable<Guid> accountIds,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var ids = accountIds.Distinct().ToList();

        if (ids.Count == 0)
            return false;

        var validCount = await _context.Set<Account>()
            .CountAsync(x =>
                ids.Contains(x.Id) &&
                x.TenantId == tenantId &&
                x.IsActive &&
                x.IsPostingAllowed,
                cancellationToken);

        return validCount == ids.Count;
    }

    public async Task<(List<CustomerInvoice> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? customerId,
        CustomerInvoiceStatus? status,
        DateOnly? fromDate,
        DateOnly? toDate,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<CustomerInvoice>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId);

        if (customerId.HasValue)
            query = query.Where(x => x.CustomerId == customerId.Value);

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (fromDate.HasValue)
            query = query.Where(x => x.InvoiceDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(x => x.InvoiceDate <= toDate.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();

            query = query.Where(x =>
                EF.Functions.ILike(x.InvoiceNumber, $"%{term}%") ||
                (x.CustomerReferenceNumber != null &&
                 EF.Functions.ILike(x.CustomerReferenceNumber, $"%{term}%")));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.InvoiceDate)
            .ThenBy(x => x.InvoiceNumber)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Lines)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        CustomerInvoice invoice,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<CustomerInvoice>()
            .AddAsync(invoice, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

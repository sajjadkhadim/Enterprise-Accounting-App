using Accounting.AccountsPayable.Domain.Bills.Entities;
using Accounting.AccountsPayable.Domain.Bills.Enums;
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;
using Accounting.AccountsPayable.Domain.Payments.Entities;
using Accounting.AccountsPayable.Domain.Payments.Enums;
using Accounting.AccountsPayable.Domain.Payments.Interfaces;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsPayable.Infrastructure.Payments.Repositories;

public class SupplierPaymentRepository : ISupplierPaymentRepository
{
    private readonly AppDbContext _context;

    public SupplierPaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SupplierPayment?> GetByIdAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierPayment>()
            .Include(x => x.Allocations)
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == paymentId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<SupplierPayment?> GetForUpdateAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var payment = await _context.Set<SupplierPayment>()
            .FromSqlInterpolated($@"
            SELECT *
            FROM supplier_payments
            WHERE id = {paymentId}
              AND tenant_id = {tenantId}
              AND company_id = {companyId}
            FOR UPDATE")
            .AsTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (payment is null)
            return null;

        await _context.Entry(payment)
            .Collection(x => x.Allocations)
            .LoadAsync(cancellationToken);

        return payment;
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string paymentNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierPayment>()
            .AnyAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.AccountingBookId == accountingBookId
                     && x.PaymentNumber == paymentNumber,
                cancellationToken);
    }

    public async Task<bool> SupplierExistsAsync(
        Guid supplierId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<
                Accounting.AccountsPayable.Domain.Suppliers.Entities.Supplier>()
            .AnyAsync(
                x => x.Id == supplierId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Status ==
                        Accounting.AccountsPayable.Domain.Suppliers.Enums.SupplierStatus.Active,
                cancellationToken);
    }

    public async Task<bool> BankAccountIsValidAsync(
        Guid accountId,
        Guid tenantId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await (
            from account in _context.Set<Account>()
            join chart in _context.Set<ChartOfAccounts>()
                on account.ChartOfAccountsId equals chart.Id
            where account.Id == accountId
                  && account.TenantId == tenantId
                  && account.IsActive
                  && account.IsPostingAllowed
                  && chart.TenantId == tenantId
                  && chart.AccountingBookId == accountingBookId
                  && account.AccountType ==
                     Accounting.Domain.ChartOfAccounts.Enums.AccountType.Asset
            select account.Id
        ).AnyAsync(cancellationToken);
    }

    public async Task<decimal> GetBillOutstandingBalanceAsync(
        Guid billId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var bill = await _context.Set<SupplierBill>()
            .Where(x =>
                x.Id == billId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .Select(x => new
            {
                x.CurrencyCode,
                Lines = x.Lines.Select(line => new
                {
                    line.Quantity,
                    line.UnitPrice,
                    line.DiscountPercentage,
                    line.TaxRate
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (bill is null)
            throw new KeyNotFoundException("Supplier bill not found.");

        var billTotal = bill.Lines.Sum(line =>
        {
            var subtotal = decimal.Round(
                line.Quantity * line.UnitPrice, 2);

            var discount = decimal.Round(
                subtotal * line.DiscountPercentage / 100m, 2);

            var taxableAmount = subtotal - discount;

            var tax = decimal.Round(
                taxableAmount * line.TaxRate / 100m, 2);

            return taxableAmount + tax;
        });

        var paidAmount = await _context.Set<SupplierPayment>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.Status == SupplierPaymentStatus.Posted &&
                x.CurrencyCode == bill.CurrencyCode)
            .SelectMany(x => x.Allocations)
            .Where(x => x.SupplierBillId == billId)
            .SumAsync(
                x => (decimal?)x.Amount,
                cancellationToken) ?? 0m;

        var creditedAmount = await _context
            .Set<SupplierCreditNoteApplication>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.SupplierBillId == billId)
            .SumAsync(
                x => (decimal?)x.Amount,
                cancellationToken) ?? 0m;

        return decimal.Round(
            billTotal - paidAmount - creditedAmount, 2);
    }

    public async Task<bool> BillIsValidForPaymentAsync(
        Guid billId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid supplierId,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierBill>()
            .AnyAsync(x =>
                x.Id == billId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.SupplierId == supplierId &&
                x.CurrencyCode == currencyCode &&
                (x.Status == BillStatus.Posted ||
                 x.Status == BillStatus.PartiallyPaid),
                cancellationToken);
    }

    public async Task<(IReadOnlyList<SupplierPayment> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? paymentNumber,
        Guid? supplierId,
        SupplierPaymentStatus? status,
        DateOnly? fromDate,
        DateOnly? toDate,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<SupplierPayment>()
            .AsNoTracking()
            .Include(x => x.Allocations)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(paymentNumber))
        {
            query = query.Where(x =>
                EF.Functions.ILike(
                    x.PaymentNumber,
                    $"%{paymentNumber.Trim()}%"));
        }

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (fromDate.HasValue)
            query = query.Where(x => x.PaymentDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(x => x.PaymentDate <= toDate.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.PaymentDate)
            .ThenByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        SupplierPayment payment,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<SupplierPayment>()
            .AddAsync(payment, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
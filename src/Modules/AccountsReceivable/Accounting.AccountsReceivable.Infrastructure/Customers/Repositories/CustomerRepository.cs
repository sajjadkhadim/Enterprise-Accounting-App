
using Accounting.AccountsReceivable.Domain.Customers.Entities;
using Accounting.AccountsReceivable.Domain.Customers.Enums;
using Accounting.AccountsReceivable.Domain.Customers.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsReceivable.Infrastructure.Customers.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Customer?> GetByIdAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<Customer>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == customerId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<Customer?> GetForUpdateAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<Customer>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM customers
                WHERE id = {customerId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .AsTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> ExistsByCodeAsync(
        Guid tenantId,
        Guid companyId,
        string customerCode,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<Customer>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.CustomerCode == customerCode,
                cancellationToken);
    }

    public async Task<(List<Customer> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? searchTerm,
        CustomerStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Customer>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();

            query = query.Where(x =>
                EF.Functions.ILike(x.CustomerCode, $"%{term}%") ||
                EF.Functions.ILike(x.Name, $"%{term}%") ||
                (x.LegalName != null &&
                 EF.Functions.ILike(x.LegalName, $"%{term}%")) ||
                (x.Email != null &&
                 EF.Functions.ILike(x.Email, $"%{term}%")));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.CustomerCode)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<Customer>()
            .AddAsync(customer, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

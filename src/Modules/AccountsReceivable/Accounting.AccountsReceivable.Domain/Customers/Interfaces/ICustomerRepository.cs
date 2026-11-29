
using Accounting.AccountsReceivable.Domain.Customers.Entities;
using Accounting.AccountsReceivable.Domain.Customers.Enums;

namespace Accounting.AccountsReceivable.Domain.Customers.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<Customer?> GetForUpdateAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(
        Guid tenantId,
        Guid companyId,
        string customerCode,
        CancellationToken cancellationToken = default);

    Task<(List<Customer> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? searchTerm,
        CustomerStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

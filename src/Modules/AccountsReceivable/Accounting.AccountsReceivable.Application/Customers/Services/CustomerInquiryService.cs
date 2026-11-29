
using Accounting.AccountsReceivable.Application.Customers.DTOs;
using Accounting.AccountsReceivable.Domain.Customers.Enums;
using Accounting.AccountsReceivable.Domain.Customers.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Customers.Services;

public sealed class CustomerInquiryService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CustomerInquiryService(
        ICustomerRepository customerRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _customerRepository = customerRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<CustomerResponse> GetByIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var (tenantId, companyId) = GetContext();

        var customer = await _customerRepository.GetByIdAsync(
            customerId,
            tenantId,
            companyId,
            cancellationToken);

        if (customer is null)
        {
            throw new KeyNotFoundException("Customer not found.");
        }

        return Map(customer);
    }

    public async Task<(List<CustomerResponse> Items, int TotalCount)> SearchAsync(
        string? searchTerm,
        CustomerStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var (tenantId, companyId) = GetContext();

        var result = await _customerRepository.SearchAsync(
            tenantId,
            companyId,
            searchTerm,
            status,
            pageNumber,
            pageSize,
            cancellationToken);

        return (
            result.Items.Select(Map).ToList(),
            result.TotalCount);
    }

    private (Guid TenantId, Guid CompanyId) GetContext()
    {
        if (_tenantContext.TenantId is not Guid tenantId ||
            tenantId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "A valid tenant context is required.");
        }

        if (_companyContext.CompanyId is not Guid companyId ||
            companyId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "A company must be selected.");
        }

        return (tenantId, companyId);
    }

    private static CustomerResponse Map(
        Accounting.AccountsReceivable.Domain.Customers.Entities.Customer customer)
    {
        return new CustomerResponse(
            customer.Id,
            customer.CompanyId,
            customer.CustomerCode,
            customer.Name,
            customer.LegalName,
            customer.TaxRegistrationNumber,
            customer.Email,
            customer.Phone,
            customer.Address,
            customer.CountryCode,
            customer.CurrencyCode,
            customer.PaymentTermsDays,
            customer.CreditLimit,
            customer.Status,
            customer.CreatedAtUtc);
    }
}

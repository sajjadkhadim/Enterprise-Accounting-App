
using Accounting.AccountsReceivable.Application.Customers.DTOs;
using Accounting.AccountsReceivable.Domain.Customers.Entities;
using Accounting.AccountsReceivable.Domain.Customers.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Customers.Services;

public sealed class CreateCustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerService(
        ICustomerRepository customerRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerResponse> ExecuteAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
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

        var customerCode = request.CustomerCode.Trim().ToUpperInvariant();

        var exists = await _customerRepository.ExistsByCodeAsync(
            tenantId,
            companyId,
            customerCode,
            cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException(
                "A customer with this code already exists.");
        }

        var customer = new Customer(
            tenantId,
            companyId,
            customerCode,
            request.Name,
            request.CountryCode,
            request.CurrencyCode,
            request.PaymentTermsDays,
            request.CreditLimit,
            request.LegalName,
            request.TaxRegistrationNumber,
            request.Email,
            request.Phone,
            request.Address);

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await _customerRepository.AddAsync(customer, ct);
            await _customerRepository.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);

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

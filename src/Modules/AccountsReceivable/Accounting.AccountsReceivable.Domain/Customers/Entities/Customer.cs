
using Accounting.AccountsReceivable.Domain.Customers.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.AccountsReceivable.Domain.Customers.Entities;

public sealed class Customer : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public string CustomerCode { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? LegalName { get; private set; }

    public string? TaxRegistrationNumber { get; private set; }

    public string? Email { get; private set; }

    public string? Phone { get; private set; }

    public string? Address { get; private set; }

    public string CountryCode { get; private set; } = string.Empty;

    public string CurrencyCode { get; private set; } = string.Empty;

    public int PaymentTermsDays { get; private set; }

    public decimal CreditLimit { get; private set; }

    public CustomerStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Customer()
    {
    }

    public Customer(
        Guid tenantId,
        Guid companyId,
        string customerCode,
        string name,
        string countryCode,
        string currencyCode,
        int paymentTermsDays = 0,
        decimal creditLimit = 0,
        string? legalName = null,
        string? taxRegistrationNumber = null,
        string? email = null,
        string? phone = null,
        string? address = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(customerCode))
            throw new ArgumentException("Customer code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(countryCode) ||
            countryCode.Trim().Length != 2)
            throw new ArgumentException(
                "Country code must contain exactly two characters.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException(
                "Currency code must contain exactly three characters.");

        if (paymentTermsDays < 0)
            throw new ArgumentOutOfRangeException(
                nameof(paymentTermsDays));

        if (creditLimit < 0)
            throw new ArgumentOutOfRangeException(nameof(creditLimit));

        CompanyId = companyId;
        CustomerCode = customerCode.Trim().ToUpperInvariant();
        Name = name.Trim();
        LegalName = NormalizeOptional(legalName);
        TaxRegistrationNumber = NormalizeOptional(taxRegistrationNumber);
        Email = NormalizeOptional(email);
        Phone = NormalizeOptional(phone);
        Address = NormalizeOptional(address);
        CountryCode = countryCode.Trim().ToUpperInvariant();
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        PaymentTermsDays = paymentTermsDays;
        CreditLimit = decimal.Round(creditLimit, 2);
        Status = CustomerStatus.Active;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string name,
        string? legalName,
        string? taxRegistrationNumber,
        string? email,
        string? phone,
        string? address,
        string countryCode)
    {
        if (Status == CustomerStatus.Inactive)
            throw new InvalidOperationException(
                "Inactive customers cannot be updated.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(countryCode) ||
            countryCode.Trim().Length != 2)
            throw new ArgumentException(
                "Country code must contain exactly two characters.");

        Name = name.Trim();
        LegalName = NormalizeOptional(legalName);
        TaxRegistrationNumber = NormalizeOptional(taxRegistrationNumber);
        Email = NormalizeOptional(email);
        Phone = NormalizeOptional(phone);
        Address = NormalizeOptional(address);
        CountryCode = countryCode.Trim().ToUpperInvariant();
    }

    public void UpdateCreditTerms(
        int paymentTermsDays,
        decimal creditLimit)
    {
        if (paymentTermsDays < 0)
            throw new ArgumentOutOfRangeException(
                nameof(paymentTermsDays));

        if (creditLimit < 0)
            throw new ArgumentOutOfRangeException(nameof(creditLimit));

        PaymentTermsDays = paymentTermsDays;
        CreditLimit = decimal.Round(creditLimit, 2);
    }

    public void ChangeStatus(CustomerStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentException("Invalid customer status.");

        Status = status;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

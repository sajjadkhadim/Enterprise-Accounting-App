
namespace Accounting.AccountsReceivable.Application.Customers.DTOs;

public sealed record CreateCustomerRequest(
    string CustomerCode,
    string Name,
    string CountryCode,
    string CurrencyCode,
    int PaymentTermsDays,
    decimal CreditLimit,
    string? LegalName,
    string? TaxRegistrationNumber,
    string? Email,
    string? Phone,
    string? Address);

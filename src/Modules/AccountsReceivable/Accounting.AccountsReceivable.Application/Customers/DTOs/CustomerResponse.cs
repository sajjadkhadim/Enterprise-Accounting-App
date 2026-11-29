
using Accounting.AccountsReceivable.Domain.Customers.Enums;

namespace Accounting.AccountsReceivable.Application.Customers.DTOs;

public sealed record CustomerResponse(
    Guid Id,
    Guid CompanyId,
    string CustomerCode,
    string Name,
    string? LegalName,
    string? TaxRegistrationNumber,
    string? Email,
    string? Phone,
    string? Address,
    string CountryCode,
    string CurrencyCode,
    int PaymentTermsDays,
    decimal CreditLimit,
    CustomerStatus Status,
    DateTime CreatedAtUtc);

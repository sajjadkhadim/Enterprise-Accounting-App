namespace Accounting.FixedAssets.Application.Insurance.DTOs;

public sealed record InsurancePremiumExpenseReportDto(
    Guid PaymentId,
    Guid PolicyId,
    string PolicyNumber,
    string InsurerName,
    DateOnly PaymentDate,
    decimal Amount,
    string CurrencyCode,
    string? PaymentReference,
    Guid? JournalEntryId,
    string? JournalNumber);
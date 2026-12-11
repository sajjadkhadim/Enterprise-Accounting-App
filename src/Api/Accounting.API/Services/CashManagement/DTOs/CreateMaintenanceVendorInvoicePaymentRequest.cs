namespace Accounting.API.Services.CashManagement.DTOs;

public sealed record CreateMaintenanceVendorInvoicePaymentRequest(
    Guid BankAccountId,
    string TransactionNumber,
    string PaymentReference,
    DateOnly PaymentDate,
    decimal Amount,
    string CurrencyCode,
    string? Notes);

namespace Accounting.FixedAssets.Application.Leases.DTOs;

public sealed record RecordLeasePaymentRequest(
    Guid LeaseId,
    Guid PaymentScheduleId,
    Guid CashAccountId,
    DateOnly PaymentDate,
    decimal Amount,
    string CurrencyCode,
    string? PaymentReference);

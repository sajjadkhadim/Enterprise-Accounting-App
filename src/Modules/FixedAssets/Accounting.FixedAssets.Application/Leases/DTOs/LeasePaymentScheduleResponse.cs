
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Application.Leases.DTOs;

public sealed record LeasePaymentScheduleResponse(
    Guid Id,
    Guid LeaseId,
    int PeriodNumber,
    DateOnly DueDate,
    decimal OpeningLiability,
    decimal PaymentAmount,
    decimal InterestPayment,
    decimal PrincipalPayment,
    decimal ClosingLiability,
    decimal AmountPaid,
    string CurrencyCode,
    LeasePaymentStatus Status,
    DateTime? PaidAt);

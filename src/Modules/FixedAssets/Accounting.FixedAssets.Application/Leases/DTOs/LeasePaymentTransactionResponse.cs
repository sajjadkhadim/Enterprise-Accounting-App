using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Application.Leases.DTOs;

public sealed record LeasePaymentTransactionResponse(
    Guid Id,
    Guid LeaseId,
    Guid PaymentScheduleId,
    Guid CashAccountId,
    DateOnly PaymentDate,
    decimal Amount,
    string CurrencyCode,
    string? PaymentReference,
    Guid? JournalEntryId,
    LeasePaymentTransactionStatus Status,
    DateTime CreatedAtUtc)
{
    public static LeasePaymentTransactionResponse FromEntity(
        LeasePaymentTransaction transaction)
    {
        return new LeasePaymentTransactionResponse(
            transaction.Id,
            transaction.LeaseId,
            transaction.PaymentScheduleId,
            transaction.CashAccountId,
            transaction.PaymentDate,
            transaction.Amount,
            transaction.CurrencyCode,
            transaction.PaymentReference,
            transaction.JournalEntryId,
            transaction.Status,
            transaction.CreatedAtUtc);
    }
}
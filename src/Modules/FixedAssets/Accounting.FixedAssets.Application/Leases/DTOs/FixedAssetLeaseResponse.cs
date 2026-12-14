using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Application.Leases.DTOs;

public sealed record FixedAssetLeaseResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid FixedAssetId,
    string LeaseNumber,
    string Description,
    string LessorName,
    LeaseClassification Classification,
    LeaseStatus Status,
    DateOnly CommencementDate,
    DateOnly StartDate,
    DateOnly EndDate,
    string CurrencyCode,
    LeasePaymentFrequency PaymentFrequency,
    LeasePaymentTiming PaymentTiming,
    decimal PeriodicPayment,
    decimal DiscountRate,
    LeaseDiscountRateType DiscountRateType,
    int PaymentCount,
    decimal InitialLeaseLiability,
    decimal InitialRightOfUseAsset,
    DateTime CreatedAtUtc,
    DateTime? ApprovedAtUtc,
    DateTime? ActivatedAtUtc)
{
    public static FixedAssetLeaseResponse FromEntity(FixedAssetLease lease)
    {
        ArgumentNullException.ThrowIfNull(lease);

        return new FixedAssetLeaseResponse(
            lease.Id,
            lease.CompanyId,
            lease.AccountingBookId,
            lease.FixedAssetId,
            lease.LeaseNumber,
            lease.Description,
            lease.LessorName,
            lease.Classification,
            lease.Status,
            lease.CommencementDate,
            lease.StartDate,
            lease.EndDate,
            lease.CurrencyCode,
            lease.PaymentFrequency,
            lease.PaymentTiming,
            lease.PeriodicPayment,
            lease.DiscountRate,
            lease.DiscountRateType,
            lease.PaymentCount,
            lease.InitialLeaseLiability,
            lease.InitialRightOfUseAsset,
            lease.CreatedAtUtc,
            lease.ApprovedAtUtc,
            lease.ActivatedAtUtc);
    }
}
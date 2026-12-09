namespace Accounting.FixedAssets.Application.Insurance.DTOs;

public sealed record InsurancePolicyRenewalHistoryDto(
    Guid RenewalHistoryId,
    Guid OriginalPolicyId,
    string OriginalPolicyNumber,
    Guid RenewedPolicyId,
    string RenewedPolicyNumber,
    DateOnly OriginalStartDate,
    DateOnly OriginalEndDate,
    DateOnly RenewedStartDate,
    DateOnly RenewedEndDate,
    decimal PreviousCoverageAmount,
    decimal NewCoverageAmount,
    decimal CoverageChange,
    decimal PreviousPremiumAmount,
    decimal NewPremiumAmount,
    decimal PremiumChange,
    string CurrencyCode,
    Guid RenewedByUserId,
    DateTime RenewedAtUtc);
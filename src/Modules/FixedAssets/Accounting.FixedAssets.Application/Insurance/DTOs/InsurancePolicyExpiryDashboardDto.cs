namespace Accounting.FixedAssets.Application.Insurance.DTOs;

public sealed record InsurancePolicyExpiryDashboardDto(
    DateOnly AsOfDate,
    int ActivePolicyCount,
    int ExpiringWithin30Days,
    int ExpiringWithin60Days,
    int ExpiringWithin90Days,
    int ExpiredPolicyCount,
    IReadOnlyList<InsuranceCoverageByCurrencyDto> CoverageExpiringWithin90Days,
    IReadOnlyList<InsuranceExpiryByInsurerDto> InsurerSummaries);

public sealed record InsuranceExpiryByInsurerDto(
    string InsurerName,
    int PolicyCount,
    decimal TotalCoverageAmount,
    string CurrencyCode);

public sealed record InsuranceCoverageByCurrencyDto(
string CurrencyCode,
decimal TotalCoverageAmount);
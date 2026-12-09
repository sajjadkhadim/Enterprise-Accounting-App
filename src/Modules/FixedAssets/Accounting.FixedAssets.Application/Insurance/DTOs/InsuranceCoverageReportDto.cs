namespace Accounting.FixedAssets.Application.Insurance.DTOs;

public sealed record InsuranceCoverageReportDto(
    Guid CoverageId,
    Guid PolicyId,
    string PolicyNumber,
    string InsurerName,
    Guid FixedAssetId,
    decimal InsuredValue,
    decimal PolicyCoverageAmount,
    decimal CoverageUtilizationPercentage,
    string CurrencyCode,
    string PolicyStatus,
    DateOnly PolicyStartDate,
    DateOnly PolicyEndDate);
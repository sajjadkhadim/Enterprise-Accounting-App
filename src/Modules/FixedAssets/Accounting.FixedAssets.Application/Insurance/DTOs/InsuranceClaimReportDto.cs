namespace Accounting.FixedAssets.Application.Insurance.DTOs;

public sealed record InsuranceClaimReportDto(
    Guid ClaimId,
    string ClaimNumber,
    Guid PolicyId,
    string PolicyNumber,
    string InsurerName,
    Guid FixedAssetId,
    DateOnly IncidentDate,
    DateOnly ClaimDate,
    decimal ClaimedAmount,
    decimal ApprovedAmount,
    decimal SettledAmount,
    decimal OutstandingAmount,
    string CurrencyCode,
    string Status,
    Guid? ApprovalJournalEntryId,
    string? ApprovalJournalNumber,
    Guid? SettlementJournalEntryId,
    string? SettlementJournalNumber);
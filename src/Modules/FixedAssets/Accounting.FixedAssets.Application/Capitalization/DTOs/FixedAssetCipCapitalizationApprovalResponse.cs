namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipCapitalizationApprovalResponse(
    Guid Id,
    Guid CipProjectId,
    decimal RequestedAmount,
    string CurrencyCode,
    Guid RequestedByUserId,
    DateTime RequestedAtUtc,
    string Status,
    Guid? ReviewedByUserId,
    DateTime? ReviewedAtUtc,
    string? ReviewComments,
    Guid? CapitalizedFixedAssetId,
    Guid? CapitalizationJournalEntryId,
    DateTime? ConsumedAtUtc);
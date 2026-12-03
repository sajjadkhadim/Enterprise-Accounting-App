using Accounting.FixedAssets.Domain.Revaluations.Enums;

namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record AssetRevaluationResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid FixedAssetId,
    string ReferenceNumber,
    string Reason,
    AssetRevaluationType RevaluationType,
    AssetRevaluationStatus Status,
    DateOnly RevaluationDate,
    decimal PreviousCarryingValue,
    decimal NewCarryingValue,
    decimal AdjustmentAmount,
    string CurrencyCode,
    string? ValuationMethod,
    string? ValuationReference,
    Guid? JournalEntryId,
    Guid? ReversalJournalEntryId,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc,
    Guid? ApprovedByUserId,
    DateTime? ApprovedAtUtc,
    DateTime? PostedAtUtc,
    DateTime? ReversedAtUtc,
    DateTime? CancelledAtUtc);

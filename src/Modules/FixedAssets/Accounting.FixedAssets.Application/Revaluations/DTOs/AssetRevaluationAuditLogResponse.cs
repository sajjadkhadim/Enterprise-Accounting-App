using Accounting.FixedAssets.Domain.Revaluations.Enums;

namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record AssetRevaluationAuditLogResponse(
    Guid Id,
    Guid RevaluationId,
    AssetRevaluationAuditAction Action,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc,
    string? Reason,
    decimal? PreviousCarryingValue,
    decimal? NewCarryingValue,
    Guid? JournalEntryId);
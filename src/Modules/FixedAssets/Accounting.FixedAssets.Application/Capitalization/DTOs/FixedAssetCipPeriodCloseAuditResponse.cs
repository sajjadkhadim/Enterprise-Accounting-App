namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipPeriodCloseAuditResponse(
    Guid Id,
    Guid PeriodCloseId,
    string Action,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc,
    string? Comments);
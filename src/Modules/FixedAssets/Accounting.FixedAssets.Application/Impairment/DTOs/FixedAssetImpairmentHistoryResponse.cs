namespace Accounting.FixedAssets.Application.Impairment.DTOs;

public sealed record FixedAssetImpairmentHistoryResponse(
    Guid Id,
    Guid ImpairmentId,
    int Status,
    string Action,
    Guid PerformedByUserId,
    string? Notes,
    DateTime PerformedAtUtc);
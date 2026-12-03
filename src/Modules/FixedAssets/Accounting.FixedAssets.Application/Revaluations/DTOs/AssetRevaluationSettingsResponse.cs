namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record AssetRevaluationSettingsResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid RevaluationSurplusAccountId,
    Guid RevaluationDeficitAccountId,
    Guid ImpairmentLossAccountId,
    Guid ImpairmentReversalAccountId,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
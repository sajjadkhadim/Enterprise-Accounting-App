namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipPeriodCloseResponse(
    Guid Id,
    Guid AccountingBookId,
    Guid FiscalPeriodId,
    DateTime ClosedAtUtc,
    Guid ClosedByUserId,
    int TotalProjects,
    int ReconciledProjects,
    decimal TotalAccumulatedCost,
    string CurrencyCode,
    string Status,
    string? ClosingComments);
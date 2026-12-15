namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipPeriodCloseReportResponse(
    Guid PeriodCloseId,
    Guid AccountingBookId,
    Guid FiscalPeriodId,
    DateTime ClosedAtUtc,
    Guid ClosedByUserId,
    int TotalProjects,
    int ReconciledProjects,
    decimal TotalAccumulatedCost,
    string CurrencyCode,
    string Status,
    string? ClosingComments,
    IReadOnlyList<FixedAssetCipPeriodCloseAuditResponse> AuditHistory);
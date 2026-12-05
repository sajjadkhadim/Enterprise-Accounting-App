namespace Accounting.FixedAssets.Application.Periods.DTOs;

public sealed record FixedAssetPeriodCloseReadinessResponse(
    Guid AccountingBookId,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    bool CanClose,
    int UnpostedDepreciationCount,
    int PendingTransferCount,
    int UnpostedDisposalCount,
    IReadOnlyList<string> BlockingReasons);
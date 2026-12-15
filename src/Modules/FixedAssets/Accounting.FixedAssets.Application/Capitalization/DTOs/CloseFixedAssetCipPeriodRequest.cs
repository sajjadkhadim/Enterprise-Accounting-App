namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record CloseFixedAssetCipPeriodRequest(
    Guid AccountingBookId,
    Guid FiscalPeriodId,
    string? ClosingComments);
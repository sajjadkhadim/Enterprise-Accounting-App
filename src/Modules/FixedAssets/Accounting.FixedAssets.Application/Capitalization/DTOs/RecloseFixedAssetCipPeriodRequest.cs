namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record RecloseFixedAssetCipPeriodRequest(
    Guid AccountingBookId,
    Guid FiscalPeriodId,
    string? ClosingComments);
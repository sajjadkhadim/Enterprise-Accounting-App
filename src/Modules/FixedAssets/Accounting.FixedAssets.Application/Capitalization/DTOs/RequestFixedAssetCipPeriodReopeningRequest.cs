namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record RequestFixedAssetCipPeriodReopeningRequest(
    Guid AccountingBookId,
    Guid FiscalPeriodId,
    string Reason);
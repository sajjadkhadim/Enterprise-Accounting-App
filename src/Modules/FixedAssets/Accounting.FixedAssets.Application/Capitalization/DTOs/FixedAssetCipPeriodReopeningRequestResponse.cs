namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipPeriodReopeningRequestResponse(
    Guid Id,
    Guid PeriodCloseId,
    Guid AccountingBookId,
    Guid FiscalPeriodId,
    Guid RequestedByUserId,
    DateTime RequestedAtUtc,
    string Reason,
    string Status,
    Guid? ReviewedByUserId,
    DateTime? ReviewedAtUtc,
    string? ReviewComments);
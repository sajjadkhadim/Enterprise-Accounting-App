
namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record FixedAssetIntercompanySettingsResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid DueFromAccountId,
    Guid DueToAccountId,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

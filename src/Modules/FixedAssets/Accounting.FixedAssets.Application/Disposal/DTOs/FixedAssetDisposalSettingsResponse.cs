
namespace Accounting.FixedAssets.Application.Disposal.DTOs;

public sealed record FixedAssetDisposalSettingsResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid DisposalProceedsAccountId,
    Guid GainOnDisposalAccountId,
    Guid LossOnDisposalAccountId,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

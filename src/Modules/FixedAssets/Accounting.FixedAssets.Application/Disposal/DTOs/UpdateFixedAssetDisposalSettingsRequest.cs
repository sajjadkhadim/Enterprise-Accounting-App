
namespace Accounting.FixedAssets.Application.Disposal.DTOs;

public sealed record UpdateFixedAssetDisposalSettingsRequest(
    Guid DisposalProceedsAccountId,
    Guid GainOnDisposalAccountId,
    Guid LossOnDisposalAccountId);

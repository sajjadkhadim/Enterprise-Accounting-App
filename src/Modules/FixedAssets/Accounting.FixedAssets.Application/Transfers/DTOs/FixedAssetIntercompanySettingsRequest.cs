
namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record FixedAssetIntercompanySettingsRequest(
    Guid DueFromAccountId,
    Guid DueToAccountId);


namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record CreateFixedAssetAcquisitionJournalRequest(
    Guid AssetId,
    Guid OffsetAccountId,
    DateOnly JournalDate);

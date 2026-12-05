namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record FixedAssetAcquisitionJournalResponse(
    Guid AssetId,
    Guid JournalEntryId,
    string Message);
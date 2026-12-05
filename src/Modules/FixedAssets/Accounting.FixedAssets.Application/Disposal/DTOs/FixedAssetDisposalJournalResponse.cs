
namespace Accounting.FixedAssets.Application.Disposal.DTOs;

public sealed record FixedAssetDisposalJournalResponse(
    Guid DisposalId,
    Guid JournalEntryId,
    string JournalNumber,
    decimal NetBookValue,
    decimal DisposalProceeds,
    decimal GainOrLoss,
    string JournalStatus);

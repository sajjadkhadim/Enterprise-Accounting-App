
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class GetFixedAssetTransferService
{
    private readonly IFixedAssetTransferRepository _repository;

    public GetFixedAssetTransferService(
        IFixedAssetTransferRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetTransferResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken = default)
    {
        var transfer = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            transferId,
            cancellationToken);

        if (transfer is null)
            throw new InvalidOperationException(
                "Fixed asset transfer was not found.");

        return new FixedAssetTransferResponse(
            transfer.Id,
            transfer.FixedAssetId,
            transfer.FromCompanyId,
            transfer.ToCompanyId,
            transfer.FromAccountingBookId,
            transfer.ToAccountingBookId,
            transfer.ToCategoryId,
            transfer.TransferDate,
            transfer.Reason,
            transfer.Status,
            transfer.JournalEntryId,
            transfer.SourceJournalEntryId,
            transfer.DestinationJournalEntryId,
            transfer.SourceReversalJournalEntryId,
            transfer.DestinationReversalJournalEntryId,
            transfer.CreatedAtUtc,
            transfer.PostedAtUtc,
            transfer.ReversedAtUtc,
            transfer.CancelledAtUtc,
            transfer.ValuationMethod,
            transfer.TransferValue);
    }
}

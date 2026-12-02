using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class CreateFixedAssetTransferService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetTransferRepository _transferRepository;

    public CreateFixedAssetTransferService(
        IFixedAssetRepository assetRepository,
        IFixedAssetTransferRepository transferRepository)
    {
        _assetRepository = assetRepository;
        _transferRepository = transferRepository;
    }

    public async Task<FixedAssetTransferResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CreateFixedAssetTransferRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.FromCompanyId != companyId)
            throw new InvalidOperationException(
                "The source company must match the current company.");

        var asset = await _assetRepository.GetForUpdateAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.FixedAssetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException(
                "Fixed asset was not found.");

        if (asset.Status != FixedAssetStatus.Active &&
            asset.Status != FixedAssetStatus.FullyDepreciated)
            throw new InvalidOperationException(
                "Only active or fully depreciated assets can be transferred.");

        if (request.FromAccountingBookId.HasValue &&
            request.FromAccountingBookId.Value != accountingBookId)
            throw new InvalidOperationException(
                "The source accounting book must match the current accounting book.");

        var transfer = new FixedAssetTransfer(
            tenantId,
            companyId,
            accountingBookId,
            asset.Id,
            request.FromCompanyId,
            request.ToCompanyId,
            request.TransferDate,
            request.FromAccountingBookId,
            request.ToAccountingBookId,
            request.Reason);

        await _transferRepository.AddAsync(
            transfer,
            cancellationToken);

        await _transferRepository.SaveChangesAsync(
            cancellationToken);

        return new FixedAssetTransferResponse(
            transfer.Id,
            transfer.FixedAssetId,
            transfer.FromCompanyId,
            transfer.ToCompanyId,
            transfer.FromAccountingBookId,
            transfer.ToAccountingBookId,
            transfer.TransferDate,
            transfer.Reason,
            transfer.Status,
            transfer.JournalEntryId,
            transfer.CreatedAtUtc,
            transfer.PostedAtUtc);
    }
}

using Accounting.FixedAssets.Domain.Transfers.Entities;

namespace Accounting.FixedAssets.Domain.Transfers.Interfaces;

public interface IFixedAssetTransferRepository
{
    Task<FixedAssetTransfer?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetTransfer?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveTransferAsync(
        Guid tenantId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task<bool> HasPostedTransfersAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<bool> HasPendingTransfersAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetTransfer transfer,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

using Accounting.FixedAssets.Domain.Transfers.Entities;

namespace Accounting.FixedAssets.Domain.Transfers.Interfaces;

public interface IFixedAssetTransferRepository
{
    Task<FixedAssetTransfer?> GetByIdAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId, Guid transferId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetTransfer transfer,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
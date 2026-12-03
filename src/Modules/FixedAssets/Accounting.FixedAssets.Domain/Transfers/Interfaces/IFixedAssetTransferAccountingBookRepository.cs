
namespace Accounting.FixedAssets.Domain.Transfers.Interfaces;

public interface IFixedAssetTransferAccountingBookRepository
{
    Task<bool> ExistsActiveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);
}

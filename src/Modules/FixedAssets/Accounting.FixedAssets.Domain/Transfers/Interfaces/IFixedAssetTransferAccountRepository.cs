
namespace Accounting.FixedAssets.Domain.Transfers.Interfaces;

public interface IFixedAssetTransferAccountRepository
{
    Task<bool> IsValidPostingAccountAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        CancellationToken cancellationToken = default);
}

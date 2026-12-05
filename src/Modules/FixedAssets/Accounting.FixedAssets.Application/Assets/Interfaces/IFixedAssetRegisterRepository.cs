
using Accounting.FixedAssets.Application.Assets.DTOs;

namespace Accounting.FixedAssets.Application.Assets.Interfaces;

public interface IFixedAssetRegisterRepository
{
    Task<FixedAssetRegisterResponse> GetRegisterAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetRegisterQuery query,
        CancellationToken cancellationToken = default);
}

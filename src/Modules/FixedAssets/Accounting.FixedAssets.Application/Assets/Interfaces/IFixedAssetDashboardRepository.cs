using Accounting.FixedAssets.Application.Assets.DTOs;

namespace Accounting.FixedAssets.Application.Assets.Interfaces;

public interface IFixedAssetDashboardRepository
{
    Task<FixedAssetDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);
}
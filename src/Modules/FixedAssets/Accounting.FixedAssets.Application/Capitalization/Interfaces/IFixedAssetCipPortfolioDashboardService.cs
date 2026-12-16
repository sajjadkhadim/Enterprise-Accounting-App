using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipPortfolioDashboardService
{
    Task<FixedAssetCipPortfolioDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);
}
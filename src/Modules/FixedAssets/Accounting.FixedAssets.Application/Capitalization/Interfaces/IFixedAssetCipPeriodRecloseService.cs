using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipPeriodRecloseService
{
    Task<FixedAssetCipPeriodCloseResponse> ReclosePeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        RecloseFixedAssetCipPeriodRequest request,
        CancellationToken cancellationToken = default);
}
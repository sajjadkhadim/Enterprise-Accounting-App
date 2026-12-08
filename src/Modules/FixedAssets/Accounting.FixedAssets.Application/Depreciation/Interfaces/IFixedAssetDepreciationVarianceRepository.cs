

using Accounting.FixedAssets.Application.Depreciation.DTOs;

namespace Accounting.FixedAssets.Domain.Depreciation.Interfaces;

public interface IFixedAssetDepreciationVarianceRepository
{
    Task<FixedAssetDepreciationVarianceReportResponse> GetVarianceReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetDepreciationVarianceQuery query,
        CancellationToken cancellationToken = default);
}

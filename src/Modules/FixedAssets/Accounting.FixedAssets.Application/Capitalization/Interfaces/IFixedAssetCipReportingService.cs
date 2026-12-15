using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipReportingService
{
    Task<IReadOnlyList<FixedAssetCipProjectReportResponse>> GetProjectsAsync(
        Guid tenantId,
        Guid companyId,
        string? status = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipCostReportResponse>> GetProjectCostsAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);
}
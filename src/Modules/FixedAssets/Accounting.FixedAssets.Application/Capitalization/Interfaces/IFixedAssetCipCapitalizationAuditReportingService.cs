using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipCapitalizationAuditReportingService
{
    Task<FixedAssetCipCapitalizationAuditReportResponse> GetProjectAuditAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);
}
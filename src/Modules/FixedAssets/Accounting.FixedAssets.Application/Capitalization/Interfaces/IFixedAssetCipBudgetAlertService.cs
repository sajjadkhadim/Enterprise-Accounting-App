using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetAlertService
{
    Task<IReadOnlyList<FixedAssetCipBudgetAlertResponse>> GenerateAlertsAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipBudgetAlertResponse>> GetProjectAlertsAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipBudgetAlertResponse> AcknowledgeAlertAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid alertId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipBudgetAlertResponse> ResolveAlertAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid alertId,
        CancellationToken cancellationToken = default);
}
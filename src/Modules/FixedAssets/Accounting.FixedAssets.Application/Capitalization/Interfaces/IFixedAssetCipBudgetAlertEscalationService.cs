namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetAlertEscalationService
{
    Task<int> EscalateOverdueAlertsAsync(
        Guid tenantId,
        Guid companyId,
        TimeSpan escalationInterval,
        CancellationToken cancellationToken = default);
}
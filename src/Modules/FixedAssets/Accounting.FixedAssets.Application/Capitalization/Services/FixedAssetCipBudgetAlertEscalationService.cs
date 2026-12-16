using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetAlertEscalationService
    : IFixedAssetCipBudgetAlertEscalationService
{
    private readonly IFixedAssetCipBudgetAlertRepository _alertRepository;

    public FixedAssetCipBudgetAlertEscalationService(
        IFixedAssetCipBudgetAlertRepository alertRepository)
    {
        _alertRepository = alertRepository;
    }

    public async Task<int> EscalateOverdueAlertsAsync(
        Guid tenantId,
        Guid companyId,
        TimeSpan escalationInterval,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException(
                "Tenant and company IDs are required.");

        if (escalationInterval <= TimeSpan.Zero)
            throw new ArgumentException(
                "Escalation interval must be greater than zero.");

        var alerts = await _alertRepository.GetUnacknowledgedUnresolvedAsync(
            tenantId,
            companyId,
            cancellationToken);

        var now = DateTime.UtcNow;
        var escalatedCount = 0;

        foreach (var alert in alerts)
        {
            var referenceTime = alert.LastEscalatedAtUtc
                ?? alert.CreatedAtUtc;

            if (now - referenceTime < escalationInterval)
                continue;

            alert.Escalate();
            escalatedCount++;
        }

        if (escalatedCount > 0)
        {
            await _alertRepository.SaveChangesAsync(cancellationToken);
        }

        return escalatedCount;
    }
}

using Accounting.Domain.Common.Entities;

namespace Accounting.CashManagement.Domain.Forecasting.Entities;

public sealed class ForecastAdjustmentAuditLog : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid ForecastAdjustmentId { get; private set; }

    public string AdjustmentReference { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;

    public int PreviousStatus { get; private set; }
    public int NewStatus { get; private set; }

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    public string? Comments { get; private set; }

    private ForecastAdjustmentAuditLog()
    {
    }

    public ForecastAdjustmentAuditLog(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid forecastAdjustmentId,
        string adjustmentReference,
        string action,
        int previousStatus,
        int newStatus,
        Guid performedByUserId,
        string? comments = null)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.", nameof(accountingBookId));

        if (forecastAdjustmentId == Guid.Empty)
            throw new ArgumentException("Forecast adjustment ID is required.", nameof(forecastAdjustmentId));

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performed by user ID is required.", nameof(performedByUserId));

        if (string.IsNullOrWhiteSpace(adjustmentReference))
            throw new ArgumentException("Adjustment reference is required.", nameof(adjustmentReference));

        if (string.IsNullOrWhiteSpace(action) || action.Length > 50)
            throw new ArgumentException("Action is required and cannot exceed 50 characters.", nameof(action));

        if (previousStatus <= 0 || newStatus <= 0)
            throw new ArgumentOutOfRangeException(nameof(previousStatus), "Statuses must be positive.");

        if (comments?.Length > 1000)
            throw new ArgumentException("Comments cannot exceed 1000 characters.", nameof(comments));

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        ForecastAdjustmentId = forecastAdjustmentId;

        AdjustmentReference = adjustmentReference.Trim();
        Action = action.Trim();

        PreviousStatus = previousStatus;
        NewStatus = newStatus;

        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;

        Comments = string.IsNullOrWhiteSpace(comments)
            ? null
            : comments.Trim();
    }
}

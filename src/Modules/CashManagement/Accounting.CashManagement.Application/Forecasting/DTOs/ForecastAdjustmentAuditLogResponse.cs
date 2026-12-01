
namespace Accounting.CashManagement.Application.Forecasting.DTOs;

public sealed record ForecastAdjustmentAuditLogResponse(
    Guid Id,
    Guid ForecastAdjustmentId,
    string AdjustmentReference,
    string Action,
    int PreviousStatus,
    int NewStatus,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc,
    string? Comments);

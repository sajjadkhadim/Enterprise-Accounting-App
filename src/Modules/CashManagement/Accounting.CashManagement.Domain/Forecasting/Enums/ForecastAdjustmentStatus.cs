namespace Accounting.CashManagement.Domain.Forecasting.Enums;

public enum ForecastAdjustmentStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Rejected = 4,
    Cancelled = 5
}
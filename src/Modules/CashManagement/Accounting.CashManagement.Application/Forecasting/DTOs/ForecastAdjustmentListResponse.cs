namespace Accounting.CashManagement.Application.Forecasting.DTOs;

public sealed record ForecastAdjustmentListResponse(
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages,
    IReadOnlyList<ForecastAdjustmentResponse> Items);
using Accounting.CashManagement.Domain.Forecasting.Enums;

namespace Accounting.CashManagement.Application.Forecasting.DTOs;

public sealed record ForecastAdjustmentResponse(
    Guid Id,
    Guid AccountingBookId,
    Guid? BankAccountId,
    string Reference,
    string Description,
    ForecastAdjustmentType AdjustmentType,
    ForecastAdjustmentStatus Status,
    DateOnly ExpectedDate,
    decimal Amount,
    string CurrencyCode,
    Guid CreatedByUserId,
    Guid? ApprovedByUserId,
    DateTime CreatedAtUtc,
    DateTime? ApprovedAtUtc);
using Accounting.CashManagement.Domain.Forecasting.Enums;

namespace Accounting.CashManagement.Application.Forecasting.DTOs;

public sealed record UpdateForecastAdjustmentRequest(
    Guid? BankAccountId,
    string Reference,
    string Description,
    ForecastAdjustmentType AdjustmentType,
    DateOnly ExpectedDate,
    decimal Amount,
    string CurrencyCode);
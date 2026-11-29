namespace Accounting.AccountsReceivable.Application.Reports.DTOs;

public sealed record CustomerAgingSummaryResponse(
    DateOnly AsOfDate,
    IReadOnlyList<CustomerAgingResponse> Customers,
    decimal Current,
    decimal Days1To30,
    decimal Days31To60,
    decimal Days61To90,
    decimal DaysOver90,
    decimal Total);
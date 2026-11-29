namespace Accounting.AccountsReceivable.Application.Reports.DTOs;

public sealed record CustomerAgingResponse(
    Guid CustomerId,
    string CustomerCode,
    string CustomerName,
    decimal Current,
    decimal Days1To30,
    decimal Days31To60,
    decimal Days61To90,
    decimal DaysOver90,
    decimal Total);
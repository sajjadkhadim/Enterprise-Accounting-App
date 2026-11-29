namespace Accounting.AccountsReceivable.Domain.Reports.Models;

public sealed record CustomerAgingData(
    Guid CustomerId,
    string CustomerCode,
    string CustomerName,
    decimal Current,
    decimal Days1To30,
    decimal Days31To60,
    decimal Days61To90,
    decimal DaysOver90)
{
    public decimal Total =>
        Current + Days1To30 + Days31To60 +
        Days61To90 + DaysOver90;
}
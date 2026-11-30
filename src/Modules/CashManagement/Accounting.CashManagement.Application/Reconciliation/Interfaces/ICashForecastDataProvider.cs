
namespace Accounting.CashManagement.Application.Reconciliation.Interfaces;

public interface ICashForecastDataProvider
{
    Task<IReadOnlyList<CashForecastSource>> GetOutstandingReceivablesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CashForecastSource>> GetOutstandingPayablesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CancellationToken cancellationToken = default);
}

public sealed record CashForecastSource(
    Guid SourceId,
    string Reference,
    string Description,
    DateOnly DueDate,
    decimal OutstandingAmount,
    string CurrencyCode);

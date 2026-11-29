using Accounting.AccountsReceivable.Application.Reports.DTOs;
using Accounting.AccountsReceivable.Domain.Reports.Interfaces;

namespace Accounting.AccountsReceivable.Application.Reports.Services;

public sealed class CustomerAgingReportService
{
    private readonly IAccountsReceivableReportRepository _repository;

    public CustomerAgingReportService(
        IAccountsReceivableReportRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerAgingSummaryResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        Guid? customerId = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        var agingData = await _repository.GetCustomerAgingAsync(
            tenantId,
            companyId,
            accountingBookId,
            asOfDate,
            customerId,
            cancellationToken);

        var customers = agingData
            .Select(x => new CustomerAgingResponse(
                x.CustomerId,
                x.CustomerCode,
                x.CustomerName,
                x.Current,
                x.Days1To30,
                x.Days31To60,
                x.Days61To90,
                x.DaysOver90,
                x.Total))
            .ToList();

        return new CustomerAgingSummaryResponse(
            asOfDate,
            customers,
            customers.Sum(x => x.Current),
            customers.Sum(x => x.Days1To30),
            customers.Sum(x => x.Days31To60),
            customers.Sum(x => x.Days61To90),
            customers.Sum(x => x.DaysOver90),
            customers.Sum(x => x.Total));
    }
}
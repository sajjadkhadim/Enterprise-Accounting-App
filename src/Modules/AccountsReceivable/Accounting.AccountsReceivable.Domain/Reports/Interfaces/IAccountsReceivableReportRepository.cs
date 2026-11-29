using Accounting.AccountsReceivable.Domain.Reports.Models;

namespace Accounting.AccountsReceivable.Domain.Reports.Interfaces;

public interface IAccountsReceivableReportRepository
{
    Task<IReadOnlyList<CustomerAgingData>> GetCustomerAgingAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        Guid? customerId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CustomerStatementTransaction>> GetCustomerStatementTransactionsAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid customerId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default);
}
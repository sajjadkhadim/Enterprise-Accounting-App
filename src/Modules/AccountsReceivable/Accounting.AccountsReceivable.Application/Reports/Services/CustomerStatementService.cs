using Accounting.AccountsReceivable.Application.Reports.DTOs;
using Accounting.AccountsReceivable.Domain.Reports.Interfaces;
using Accounting.AccountsReceivable.Domain.Customers.Interfaces;

namespace Accounting.AccountsReceivable.Application.Reports.Services;

public sealed class CustomerStatementService
{
    private readonly IAccountsReceivableReportRepository _reportRepository;
    private readonly ICustomerRepository _customerRepository;

    public CustomerStatementService(
        IAccountsReceivableReportRepository reportRepository,
        ICustomerRepository customerRepository)
    {
        _reportRepository = reportRepository;
        _customerRepository = customerRepository;
    }

    public async Task<CustomerStatementResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid customerId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required.");

        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        var customer = await _customerRepository.GetByIdAsync(
            customerId,
            tenantId,
            companyId,
            cancellationToken);

        if (customer is null)
            throw new KeyNotFoundException("Customer was not found.");

        var openingTransactions =
            await _reportRepository.GetCustomerStatementTransactionsAsync(
                tenantId,
                companyId,
                accountingBookId,
                customerId,
                DateOnly.MinValue,
                fromDate.AddDays(-1),
                cancellationToken);

        var periodTransactions =
            await _reportRepository.GetCustomerStatementTransactionsAsync(
                tenantId,
                companyId,
                accountingBookId,
                customerId,
                fromDate,
                toDate,
                cancellationToken);

        var openingBalance = openingTransactions.Sum(x => x.Debit - x.Credit);

        var runningBalance = openingBalance;

        var lines = periodTransactions
            .OrderBy(x => x.TransactionDate)
            .ThenBy(x => x.TransactionId)
            .Select(x =>
            {
                runningBalance += x.Debit - x.Credit;

                return new CustomerStatementLineResponse(
                    x.TransactionId,
                    x.TransactionDate,
                    x.ReferenceNumber,
                    x.Description,
                    x.TransactionType,
                    x.Debit,
                    x.Credit,
                    runningBalance);
            })
            .ToList();

        var totalDebits = periodTransactions.Sum(x => x.Debit);
        var totalCredits = periodTransactions.Sum(x => x.Credit);

        return new CustomerStatementResponse(
            customer.Id,
            customer.CustomerCode,
            customer.Name,
            customer.CurrencyCode,
            fromDate,
            toDate,
            openingBalance,
            lines,
            totalDebits,
            totalCredits,
            openingBalance + totalDebits - totalCredits);
    }
}

using Accounting.CashManagement.Application.Transactions.DTOs;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Transactions.Services;

public sealed class CashTransactionInquiryService
{
    private readonly ICashTransactionRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CashTransactionInquiryService(
        ICashTransactionRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<CashTransactionResponse> ExecuteAsync(
        Guid transactionId,
        CancellationToken cancellationToken = default)
    {
        if (transactionId == Guid.Empty)
            throw new ArgumentException("Transaction ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        var transaction = await _repository.GetByIdAsync(
            transactionId,
            tenantId!.Value,
            companyId!.Value,
            cancellationToken);

        if (transaction is null)
            throw new KeyNotFoundException("Cash transaction was not found.");

        return new CashTransactionResponse(
            transaction.Id,
            transaction.CompanyId,
            transaction.AccountingBookId,
            transaction.BankAccountId,
            transaction.CounterAccountId,
            transaction.TransactionNumber,
            transaction.Reference,
            transaction.Description,
            transaction.TransactionDate,
            transaction.TransactionType,
            transaction.Status,
            transaction.Amount,
            transaction.CurrencyCode,
            transaction.JournalEntryId,
            transaction.ReversalJournalEntryId,
            transaction.CreatedAtUtc);
    }
}

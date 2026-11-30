
using Accounting.CashManagement.Application.Transactions.DTOs;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Transactions.Services;

public sealed class CashTransactionListService
{
    private readonly ICashTransactionRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CashTransactionListService(
        ICashTransactionRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<CashTransactionListResponse>> ExecuteAsync(
        Guid accountingBookId,
        Guid? bankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is invalid.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        var transactions = await _repository.SearchAsync(
            tenantId!.Value,
            companyId!.Value,
            accountingBookId,
            bankAccountId,
            cancellationToken);

        return transactions.Select(x => new CashTransactionListResponse(
            x.Id,
            x.BankAccountId,
            x.TransactionNumber,
            x.Reference,
            x.Description,
            x.TransactionDate,
            x.TransactionType,
            x.Status,
            x.Amount,
            x.CurrencyCode,
            x.JournalEntryId)).ToList();
    }
}

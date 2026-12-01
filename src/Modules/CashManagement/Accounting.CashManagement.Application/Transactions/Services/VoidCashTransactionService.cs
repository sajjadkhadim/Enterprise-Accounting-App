
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transactions.DTOs;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Transactions.Services;

public sealed class VoidCashTransactionService
{
    private readonly ICashTransactionRepository _transactionRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public VoidCashTransactionService(
        ICashTransactionRepository transactionRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _transactionRepository = transactionRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CashTransactionResponse> ExecuteAsync(
        Guid transactionId,
        CancellationToken cancellationToken = default)
    {
        if (transactionId == Guid.Empty)
            throw new ArgumentException("Cash transaction ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var transaction = await _transactionRepository.GetForUpdateAsync(
                    transactionId,
                    tenantId.Value,
                    companyId.Value,
                    ct);

                if (transaction is null)
                    throw new KeyNotFoundException(
                        "Cash transaction was not found.");

                if (transaction.Status != CashTransactionStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft cash transactions can be voided.");

                transaction.Void();

                await _transactionRepository.SaveChangesAsync(ct);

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
            },
            cancellationToken);
    }
}

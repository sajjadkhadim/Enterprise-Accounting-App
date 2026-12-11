
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transactions.DTOs;
using Accounting.CashManagement.Domain.Transactions.Entities;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Transactions.Services;

public sealed class CreateCashTransactionService
{
    private readonly ICashTransactionRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCashTransactionService(
        ICashTransactionRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CashTransactionResponse> ExecuteAsync(
        Guid accountingBookId,
        CreateCashTransactionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        var normalizedCurrency = request.CurrencyCode?.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(normalizedCurrency) ||
            normalizedCurrency.Length != 3)
        {
            throw new ArgumentException("Currency code must contain exactly three characters.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var bankAccountIsValid = await _repository.BankAccountIsValidAsync(
                    tenantId!.Value,
                    companyId!.Value,
                    accountingBookId,
                    request.BankAccountId,
                    normalizedCurrency,
                    ct);

                if (!bankAccountIsValid)
                    throw new InvalidOperationException(
                        "The bank account is invalid, inactive, or does not match the accounting book and currency.");

                var counterAccountIsValid = await _repository.CounterAccountIsValidAsync(
                    tenantId!.Value,
                    accountingBookId,
                    request.CounterAccountId,
                    ct);

                if (!counterAccountIsValid)
                    throw new InvalidOperationException(
                        "The counter account is invalid or is not an active posting account in this accounting book.");

                var transactionNumber = request.TransactionNumber?.Trim();

                if (string.IsNullOrWhiteSpace(transactionNumber))
                    throw new ArgumentException("Transaction number is required.");

                var numberExists = await _repository.ExistsByNumberAsync(
                    tenantId!.Value,
                    companyId!.Value,
                    accountingBookId,
                    transactionNumber,
                    ct);

                if (numberExists)
                    throw new InvalidOperationException(
                        "A cash transaction with this number already exists.");

                var transaction = new CashTransaction(
                    tenantId!.Value,
                    companyId!.Value,
                    accountingBookId,
                    request.BankAccountId,
                    request.CounterAccountId,
                    transactionNumber,
                    request.Reference,
                    request.Description,
                    request.TransactionDate,
                    request.TransactionType,
                    request.Amount,
                    normalizedCurrency);

                if (request.SourceReferenceType is not null ||
                    request.SourceReferenceId is not null)
                {
                    if (string.IsNullOrWhiteSpace(request.SourceReferenceType) ||
                        request.SourceReferenceId is null)
                    {
                        throw new ArgumentException(
                            "Both source reference type and ID must be provided.");
                    }

                    transaction.SetSourceReference(
                        request.SourceReferenceType,
                        request.SourceReferenceId.Value);
                }

                await _repository.AddAsync(transaction, ct);
                await _repository.SaveChangesAsync(ct);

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

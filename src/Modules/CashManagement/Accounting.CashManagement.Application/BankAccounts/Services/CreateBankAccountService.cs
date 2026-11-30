using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class CreateBankAccountService
{
    private readonly IBankAccountRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBankAccountService(
        IBankAccountRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<BankAccountResponse> ExecuteAsync(
        CreateBankAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        if (!await _repository.AccountingBookIsValidAsync(
                tenantId.Value,
                companyId.Value,
                request.AccountingBookId,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "Accounting book does not belong to the selected company.");
        }

        if (!await _repository.GeneralLedgerAccountIsValidAsync(
                tenantId.Value,
                request.AccountingBookId,
                request.GeneralLedgerAccountId,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "The selected general ledger account is invalid or does not belong to the accounting book.");
        }

        if (await _repository.ExistsByNameAsync(
                tenantId.Value,
                companyId.Value,
                request.AccountingBookId,
                request.AccountName,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "A bank account with this name already exists in the accounting book.");
        }

        var bankAccount = new BankAccount(
            tenantId.Value,
            companyId.Value,
            request.AccountingBookId,
            request.GeneralLedgerAccountId,
            request.AccountName,
            request.BankName,
            request.BankBranch,
            request.AccountNumber,
            request.Iban,
            request.SwiftCode,
            request.CurrencyCode,
            request.AccountType,
            request.OpeningDate,
            request.OpeningBalance);

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                await _repository.AddAsync(bankAccount, ct);
                await _repository.SaveChangesAsync(ct);
                return true;
            },
            cancellationToken);

        return new BankAccountResponse(
            bankAccount.Id,
            bankAccount.CompanyId,
            bankAccount.AccountingBookId,
            bankAccount.GeneralLedgerAccountId,
            bankAccount.AccountName,
            bankAccount.BankName,
            bankAccount.BankBranch,
            bankAccount.AccountNumber,
            bankAccount.Iban,
            bankAccount.SwiftCode,
            bankAccount.CurrencyCode,
            bankAccount.AccountType,
            bankAccount.Status,
            bankAccount.OpeningDate,
            bankAccount.OpeningBalance,
            bankAccount.CreatedAtUtc);
    }
}
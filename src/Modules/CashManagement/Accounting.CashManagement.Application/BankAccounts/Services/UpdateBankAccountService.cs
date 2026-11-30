
using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class UpdateBankAccountService
{
    private readonly IBankAccountRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBankAccountService(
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

    public async Task ExecuteAsync(
        Guid bankAccountId,
        UpdateBankAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var bankAccount = await _repository.GetForUpdateAsync(
                    bankAccountId,
                    tenantId!.Value,
                    companyId!.Value,
                    ct);

                if (bankAccount is null)
                    throw new KeyNotFoundException("Bank account was not found.");

                if (bankAccount.Status == BankAccountStatus.Closed)
                    throw new InvalidOperationException(
                        "A closed bank account cannot be updated.");

                if (await _repository.ExistsByNameAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        bankAccount.AccountingBookId,
                        request.AccountName,
                        ct))
                {
                    if (!string.Equals(
                            bankAccount.AccountName,
                            request.AccountName.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "A bank account with this name already exists in the accounting book.");
                    }
                }

                if (request.GeneralLedgerAccountId.HasValue)
                {
                    var isValid = await _repository.GeneralLedgerAccountIsValidAsync(
                        tenantId!.Value,
                        bankAccount.AccountingBookId,
                        request.GeneralLedgerAccountId.Value,
                        ct);

                    if (!isValid)
                        throw new InvalidOperationException(
                            "The selected general ledger account is invalid, inactive, not a posting account, or not a cash-equivalent account.");

                    bankAccount.ChangeGeneralLedgerAccount(
                        request.GeneralLedgerAccountId.Value);
                }

                bankAccount.UpdateDetails(
                    request.AccountName,
                    request.BankName,
                    request.BankBranch,
                    request.AccountNumber,
                    request.Iban,
                    request.SwiftCode);

                await _repository.SaveChangesAsync(ct);
                return true;
            },
            cancellationToken);
    }
}

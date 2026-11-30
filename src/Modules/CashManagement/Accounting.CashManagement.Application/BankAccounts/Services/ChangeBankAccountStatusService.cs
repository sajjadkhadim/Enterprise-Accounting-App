using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class ChangeBankAccountStatusService
{
    private readonly IBankAccountRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeBankAccountStatusService(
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
        BankAccountStatus status,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (!Enum.IsDefined(status))
            throw new ArgumentException("Invalid bank account status.");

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

                bankAccount.ChangeStatus(status);

                await _repository.SaveChangesAsync(ct);
                return true;
            },
            cancellationToken);
    }
}
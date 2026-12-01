
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class CancelBankStatementService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CancelBankStatementService(
        IBankStatementRepository statementRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _statementRepository = statementRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid statementId,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException(
                "Bank statement ID is required.",
                nameof(statementId));

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var statement = await _statementRepository.GetForUpdateAsync(
                statementId,
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                ct);

            if (statement is null)
                throw new KeyNotFoundException(
                    "Bank statement was not found.");

            statement.Cancel();

            await _statementRepository.SaveChangesAsync(ct);

            return true;
        }, cancellationToken);
    }
}

using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class BankStatementExceptionHistoryService
{
    private readonly IBankStatementExceptionHistoryRepository _historyRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankStatementExceptionHistoryService(
        IBankStatementExceptionHistoryRepository historyRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _historyRepository = historyRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankStatementExceptionHistoryResponse>> ExecuteAsync(
        Guid lineId,
        CancellationToken cancellationToken = default)
    {
        if (lineId == Guid.Empty)
            throw new ArgumentException(
                "Statement line ID is required.", nameof(lineId));

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        var history = await _historyRepository.GetByStatementLineIdAsync(
            lineId,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        return history.Select(x => new BankStatementExceptionHistoryResponse(
            x.Id,
            x.BankStatementId,
            x.BankStatementLineId,
            x.Action,
            x.Reason,
            x.PerformedByUserId,
            x.PerformedAtUtc)).ToList();
    }
}
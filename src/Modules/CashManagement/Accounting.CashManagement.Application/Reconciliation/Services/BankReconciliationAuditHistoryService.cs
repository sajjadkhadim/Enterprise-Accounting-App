using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Domain.Reconciliation.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class BankReconciliationAuditHistoryService
{
    private readonly IBankReconciliationAuditLogRepository _auditLogRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankReconciliationAuditHistoryService(
        IBankReconciliationAuditLogRepository auditLogRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _auditLogRepository = auditLogRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankReconciliationAuditLogResponse>>
        ExecuteAsync(
            Guid statementId,
            CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException(
                "Bank statement ID is required.",
                nameof(statementId));

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts must be established.");

        var auditLogs = await _auditLogRepository.GetByStatementIdAsync(
            statementId,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        return auditLogs.Select(x => new BankReconciliationAuditLogResponse(
            x.Id,
            x.BankStatementId,
            x.StatementNumber,
            x.Action,
            x.PreviousStatus,
            x.NewStatus,
            x.PerformedByUserId,
            x.PerformedAtUtc,
            x.OpeningBalance,
            x.StatementClosingBalance,
            x.CalculatedClosingBalance,
            x.Difference,
            x.BalanceDifferenceConfirmed
        )).ToList();
    }
}
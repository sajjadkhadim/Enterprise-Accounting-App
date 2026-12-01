using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class AutomatedBankReconciliationAuditHistoryService
{
    private readonly IAutomatedBankReconciliationAuditLogRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public AutomatedBankReconciliationAuditHistoryService(
        IAutomatedBankReconciliationAuditLogRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<AutomatedBankReconciliationAuditResponse>>
        ExecuteAsync(
            Guid lineId,
            CancellationToken cancellationToken = default)
    {
        if (lineId == Guid.Empty)
            throw new ArgumentException("Statement line ID is required.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        var logs = await _repository.GetByStatementLineIdAsync(
            lineId,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        return logs.Select(log => new AutomatedBankReconciliationAuditResponse(
            log.Id,
            log.BankStatementId,
            log.BankStatementLineId,
            log.CandidateId,
            log.CandidateType,
            log.CandidateNumber,
            log.ConfidenceScore,
            log.Action,
            log.Reason,
            log.PerformedByUserId,
            log.PerformedAtUtc)).ToList();
    }
}
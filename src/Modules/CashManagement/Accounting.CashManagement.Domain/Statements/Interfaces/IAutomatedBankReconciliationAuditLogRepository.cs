using Accounting.CashManagement.Domain.Statements.Entities;

namespace Accounting.CashManagement.Domain.Statements.Interfaces;

public interface IAutomatedBankReconciliationAuditLogRepository
{
    Task AddAsync(
        AutomatedBankReconciliationAuditLog auditLog,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AutomatedBankReconciliationAuditLog>> GetByStatementLineIdAsync(
        Guid bankStatementLineId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> HasDecisionAsync(
        Guid bankStatementLineId,
        Guid candidateId,
        string candidateType,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
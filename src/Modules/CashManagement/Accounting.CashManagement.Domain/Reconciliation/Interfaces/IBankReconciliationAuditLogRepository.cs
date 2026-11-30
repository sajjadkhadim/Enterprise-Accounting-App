using Accounting.CashManagement.Domain.Reconciliation.Entities;

namespace Accounting.CashManagement.Domain.Reconciliation.Interfaces;

public interface IBankReconciliationAuditLogRepository
{
    Task<IReadOnlyList<BankReconciliationAuditLog>> GetByStatementIdAsync(
           Guid statementId,
           Guid tenantId,
           Guid companyId,
           CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, DateTime>> GetLatestReconciliationDatesAsync(
        IReadOnlyCollection<Guid> statementIds,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        BankReconciliationAuditLog auditLog,
        CancellationToken cancellationToken = default);
    
    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

using Accounting.CashManagement.Domain.Statements.Entities;

namespace Accounting.CashManagement.Domain.Statements.Interfaces;

public interface IBankStatementExceptionHistoryRepository
{
    Task AddAsync(
        BankStatementExceptionHistory history,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankStatementExceptionHistory>> GetByStatementLineIdAsync(
        Guid statementLineId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankStatementExceptionHistory>> GetByStatementLineIdsAsync(
        IReadOnlyCollection<Guid> statementLineIds,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

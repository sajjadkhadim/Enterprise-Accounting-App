
using Accounting.CashManagement.Domain.BankAccounts.Entities;

namespace Accounting.CashManagement.Domain.BankAccounts.Interfaces;

public interface IBankAccountStatusAuditLogRepository
{
    Task AddAsync(
        BankAccountStatusAuditLog auditLog,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankAccountStatusAuditLog>> GetByBankAccountIdAsync(
        Guid bankAccountId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

using Accounting.CashManagement.Domain.Statements.Entities;

namespace Accounting.CashManagement.Domain.Statements.Interfaces;

public interface IBankStatementExceptionAgingSettingsRepository
{
    Task<BankStatementExceptionAgingSettings?> GetByAccountingBookIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        BankStatementExceptionAgingSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Domain.Statements.Interfaces;

public interface IBankStatementReviewRepository
{
    Task<BankStatementReview?> GetByStatementIdAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<BankStatementReview?> GetForUpdateAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankStatementReview>> GetPendingApprovalAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? reviewerUserId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        BankStatementReview review,
        CancellationToken cancellationToken = default);

    Task AddHistoryAsync(
        BankStatementReviewHistory history,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankStatementReviewHistory>> GetHistoryAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
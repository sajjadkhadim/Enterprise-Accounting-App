
using Accounting.FixedAssets.Domain.Budgets.Entities;

namespace Accounting.FixedAssets.Application.Budgets.Interfaces;

public interface IFixedAssetBudgetRepository
{
    Task<bool> ExistsByCodeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string budgetCode,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetBudget budget,
        CancellationToken cancellationToken = default);

    Task AddLinesAsync(
        IEnumerable<FixedAssetBudgetLine> lines,
        CancellationToken cancellationToken = default);

    Task<FixedAssetBudget?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetBudgetLine>> GetLinesAsync(
        Guid tenantId,
        Guid budgetId,
        CancellationToken cancellationToken = default);

    Task SubmitForApprovalAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken = default);

    Task ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        Guid approvedByUserId,
        CancellationToken cancellationToken = default);

    Task RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken = default);

    Task ReviseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken = default);

    Task CloseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken = default);

    Task CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken = default);

    Task AddLineAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetBudgetLine line,
        CancellationToken cancellationToken = default);

    Task<FixedAssetBudgetLine?> GetLineByIdAsync(
        Guid tenantId,
        Guid budgetId,
        Guid lineId,
        CancellationToken cancellationToken = default);

    Task UpdateLineAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        Guid lineId,
        Guid categoryId,
        string description,
        DateOnly expectedAcquisitionDate,
        int plannedQuantity,
        decimal unitBudgetAmount,
        CancellationToken cancellationToken = default);

    Task DeleteLineAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        Guid lineId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

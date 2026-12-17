
using Accounting.Inventory.Domain.GoodsIssues.Entities;

namespace Accounting.Inventory.Domain.GoodsIssues.Interfaces;

public interface IGoodsIssueRepository
{
    Task<GoodsIssue?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid issueId,
        CancellationToken ct = default);

    Task<GoodsIssue?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string issueNumber,
        CancellationToken ct = default);

    Task<IReadOnlyList<GoodsIssue>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken ct = default);

    Task AddAsync(
        GoodsIssue issue,
        CancellationToken ct = default);

    Task SaveChangesAsync(
        CancellationToken ct = default);
}

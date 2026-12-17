using Accounting.Inventory.Application.GoodsIssues.DTOs;

namespace Accounting.Inventory.Application.GoodsIssues.Interfaces;

public interface IGoodsIssueService
{
    Task<GoodsIssueResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateGoodsIssueRequest request,
        CancellationToken ct = default);

    Task<GoodsIssueResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid issueId,
        CancellationToken ct = default);

    Task<IReadOnlyList<GoodsIssueResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken ct = default);

    Task PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid issueId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
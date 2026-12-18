
using Accounting.Purchasing.Domain.Quotations.Entities;

namespace Accounting.Purchasing.Domain.Quotations.Interfaces;

public interface ISupplierQuotationComparisonRepository
{
    Task<SupplierQuotationComparison?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<SupplierQuotationComparison> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? requestForQuotationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string comparisonNumber,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        SupplierQuotationComparison comparison,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}


using Accounting.Purchasing.Application.Quotations.DTOs;

namespace Accounting.Purchasing.Application.Quotations.Interfaces;

public interface ISupplierQuotationComparisonService
{
    Task<SupplierQuotationComparisonResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid createdByUserId,
        CreateSupplierQuotationComparisonRequest request,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationComparisonResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<SupplierQuotationComparisonResponse> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? requestForQuotationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationComparisonResponse> RecommendQuotationAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        Guid supplierQuotationId,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationComparisonResponse> CompleteAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        Guid selectedQuotationId,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationComparisonResponse> CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        CancellationToken cancellationToken = default);
}

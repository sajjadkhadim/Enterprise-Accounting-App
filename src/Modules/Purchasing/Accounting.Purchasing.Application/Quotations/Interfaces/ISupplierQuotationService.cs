using Accounting.Purchasing.Application.Quotations.DTOs;

namespace Accounting.Purchasing.Application.Quotations.Interfaces;

public interface ISupplierQuotationService
{
    Task<SupplierQuotationResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateSupplierQuotationRequest request,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplierQuotationResponse>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? rfqId = null,
        Guid? supplierId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationResponse> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationResponse> MarkUnderReviewAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationResponse> AcceptAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotationResponse> WithdrawAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default);
}
using Accounting.Purchasing.Application.Rfqs.DTOs;

namespace Accounting.Purchasing.Application.Rfqs.Interfaces;

public interface IRequestForQuotationService
{
    Task<RequestForQuotationResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateRequestForQuotationRequest request,
        CancellationToken cancellationToken = default);

    Task<RequestForQuotationResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RequestForQuotationResponse>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<RequestForQuotationResponse> PublishAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default);

    Task<RequestForQuotationResponse> CloseAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default);

    Task<RequestForQuotationResponse> CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default);
}
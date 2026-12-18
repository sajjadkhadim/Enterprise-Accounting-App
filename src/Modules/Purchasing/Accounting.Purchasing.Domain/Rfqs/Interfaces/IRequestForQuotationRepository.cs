
using Accounting.Purchasing.Domain.Rfqs.Entities;

namespace Accounting.Purchasing.Domain.Rfqs.Interfaces;

public interface IRequestForQuotationRepository
{
    Task<RequestForQuotation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RequestForQuotation>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        RequestForQuotation rfq,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string rfqNumber,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

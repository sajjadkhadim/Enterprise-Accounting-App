using Accounting.Purchasing.Domain.Rfqs.Entities;

namespace Accounting.Purchasing.Domain.Rfqs.Interfaces;

public interface IRfqSupplierInvitationRepository
{
    Task<RfqSupplierInvitation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RfqSupplierInvitation>> GetByRfqAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        Guid supplierId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        RfqSupplierInvitation invitation,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
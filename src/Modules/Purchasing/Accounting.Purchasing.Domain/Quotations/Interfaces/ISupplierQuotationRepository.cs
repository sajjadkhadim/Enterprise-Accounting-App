using Accounting.Purchasing.Domain.Quotations.Entities;

namespace Accounting.Purchasing.Domain.Quotations.Interfaces;

public interface ISupplierQuotationRepository
{
    Task<SupplierQuotation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default);

    Task<SupplierQuotation?> GetByInvitationIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<SupplierQuotation> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? rfqId,
        Guid? supplierId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string quotationNumber,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        SupplierQuotation quotation,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
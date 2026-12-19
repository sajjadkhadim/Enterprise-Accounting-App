
using Accounting.Purchasing.Application.Invoices.DTOs;

namespace Accounting.Purchasing.Application.Invoices.Interfaces;

public interface ISupplierInvoiceMatchingService
{
    Task<SupplierInvoiceMatchResponse> MatchAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid matchedByUserId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplierInvoiceMatchingAuditResponse>> GetMatchingHistoryAsync(
            Guid tenantId,
            Guid companyId,
            Guid invoiceId,
            CancellationToken cancellationToken = default);
}

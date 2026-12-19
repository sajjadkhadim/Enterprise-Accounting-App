using Accounting.Purchasing.Application.Invoices.DTOs;

namespace Accounting.Purchasing.Application.Invoices.Interfaces;

public interface ISupplierInvoiceService
{
    Task<SupplierInvoiceResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateSupplierInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<SupplierInvoiceResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplierInvoiceResponse>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? supplierId = null,
        string? invoiceNumber = null,
        CancellationToken cancellationToken = default);

    Task<SupplierInvoiceResponse> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);
}
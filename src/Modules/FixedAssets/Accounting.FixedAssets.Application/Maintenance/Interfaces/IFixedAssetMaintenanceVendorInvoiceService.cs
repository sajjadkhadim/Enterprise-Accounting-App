
using Accounting.FixedAssets.Application.Maintenance.DTOs;

namespace Accounting.FixedAssets.Application.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceVendorInvoiceService
{
    Task<MaintenanceVendorInvoiceDto> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CreateMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<MaintenanceVendorInvoiceDto> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        UpdateMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<MaintenanceVendorInvoiceDto> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorInvoiceDto>> GetByVendorAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid vendorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorInvoiceDto>> GetByWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorInvoiceDto>> GetFilteredAsync(
        Guid tenantId,
        Guid companyId,
        MaintenanceVendorInvoiceFilterRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorInvoiceAgingDto>> GetAgingReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorInvoicePaymentDto>> GetPaymentHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorPaymentReportDto>> GetPaymentReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default);

    Task<byte[]> ExportInvoicesToExcelAsync(
        Guid tenantId,
        Guid companyId,
        ExportMaintenanceVendorInvoicesRequest request,
        CancellationToken cancellationToken = default);

    Task<MaintenanceVendorInvoiceDto> RecordPaymentAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid userId,
        RecordMaintenanceVendorInvoicePaymentRequest request,
        CancellationToken cancellationToken = default);

    Task<MaintenanceVendorInvoiceDto> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid userId,
        SubmitMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<MaintenanceVendorInvoiceDto> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<MaintenanceVendorInvoiceDto> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid userId,
        RejectMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorInvoiceApprovalHistoryDto>>
        GetApprovalHistoryAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid invoiceId,
            CancellationToken cancellationToken = default);

    Task EmailInvoiceAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid userId,
        EmailMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorInvoiceEmailHistoryDto>> GetEmailHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);
}

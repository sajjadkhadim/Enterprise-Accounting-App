using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record ExportMaintenanceVendorInvoicesRequest(
    Guid AccountingBookId,
    MaintenanceVendorInvoiceApprovalStatus? ApprovalStatus,
    Guid? VendorId,
    DateOnly? FromDate,
    DateOnly? ToDate);
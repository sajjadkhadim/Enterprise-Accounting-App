using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceVendorInvoiceFilterRequest(
    Guid AccountingBookId,
    MaintenanceVendorInvoiceApprovalStatus? ApprovalStatus,
    Guid? VendorId,
    DateOnly? FromDate,
    DateOnly? ToDate);
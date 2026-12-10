using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceVendorInvoiceApprovalHistoryDto(
    Guid Id,
    Guid InvoiceId,
    MaintenanceVendorInvoiceApprovalStatus Status,
    Guid ActionByUserId,
    DateTime ActionAtUtc,
    string? Comments);
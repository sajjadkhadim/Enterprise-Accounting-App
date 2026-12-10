using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed record MaintenanceVendorInvoiceDto(
    Guid Id,
    Guid VendorId,
    Guid WorkOrderId,
    string InvoiceNumber,
    DateOnly InvoiceDate,
    DateOnly? DueDate,
    decimal Amount,
    decimal PaidAmount,
    decimal OutstandingAmount,
    bool IsPaid,
    string CurrencyCode,
    string? Notes,
    MaintenanceVendorInvoiceApprovalStatus ApprovalStatus,
    Guid? SubmittedByUserId,
    DateTime? SubmittedAtUtc,
    Guid? ApprovedByUserId,
    DateTime? ApprovedAtUtc,
    Guid? RejectedByUserId,
    DateTime? RejectedAtUtc,
    string? RejectionReason,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
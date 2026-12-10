
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceWorkOrder : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }
    public Guid? MaintenanceScheduleId { get; private set; }

    public string WorkOrderNumber { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public MaintenanceType MaintenanceType { get; private set; }
    public MaintenancePriority Priority { get; private set; }
    public MaintenanceStatus Status { get; private set; }

    public Guid? VendorId { get; private set; }
    public string? VendorName { get; private set; }
    public string? VendorContact { get; private set; }

    public DateOnly ScheduledDate { get; private set; }
    public DateOnly? StartedDate { get; private set; }
    public DateOnly? CompletedDate { get; private set; }

    public decimal EstimatedCost { get; private set; }
    public decimal ActualCost { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public string? CompletionNotes { get; private set; }

    public Guid CreatedByUserId { get; private set; }
    public Guid? CompletedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private FixedAssetMaintenanceWorkOrder() { }

    public FixedAssetMaintenanceWorkOrder(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        Guid? maintenanceScheduleId,
        string workOrderNumber,
        string title,
        string description,
        MaintenanceType maintenanceType,
        MaintenancePriority priority,
        Guid? vendorId,
        string? vendorName,
        string? vendorContact,
        DateOnly scheduledDate,
        decimal estimatedCost,
        string currencyCode,
        Guid createdByUserId)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant is required.");

        if (companyId == Guid.Empty || accountingBookId == Guid.Empty ||
            fixedAssetId == Guid.Empty)
            throw new ArgumentException("Company, accounting book and fixed asset are required.");

        if (maintenanceScheduleId == Guid.Empty)
            throw new ArgumentException("Maintenance schedule ID cannot be empty.");

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("Creator user is required.");

        if (string.IsNullOrWhiteSpace(workOrderNumber) || workOrderNumber.Length > 50)
            throw new ArgumentException("Work order number is required and cannot exceed 50 characters.");

        if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
            throw new ArgumentException("Title is required and cannot exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(description) || description.Length > 2000)
            throw new ArgumentException("Description is required and cannot exceed 2000 characters.");

        if (!Enum.IsDefined(maintenanceType))
            throw new ArgumentOutOfRangeException(nameof(maintenanceType));

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        if (vendorName?.Length > 200 || vendorContact?.Length > 200)
            throw new ArgumentException("Vendor details cannot exceed 200 characters.");

        if (scheduledDate == default)
            throw new ArgumentException("Scheduled date is required.");

        if (estimatedCost < 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedCost));

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A three-character currency code is required.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        MaintenanceScheduleId = maintenanceScheduleId;
        WorkOrderNumber = workOrderNumber.Trim().ToUpperInvariant();
        Title = title.Trim();
        Description = description.Trim();
        MaintenanceType = maintenanceType;
        Priority = priority;
        VendorId = vendorId == Guid.Empty ? null : vendorId;
        VendorName = vendorName?.Trim();
        VendorContact = vendorContact?.Trim();
        ScheduledDate = scheduledDate;
        EstimatedCost = decimal.Round(estimatedCost, 2);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        CreatedByUserId = createdByUserId;
        Status = MaintenanceStatus.Scheduled;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Start(DateOnly startedDate)
    {
        if (Status != MaintenanceStatus.Scheduled)
            throw new InvalidOperationException("Only scheduled work orders can be started.");

        if (startedDate == default || startedDate < ScheduledDate)
            throw new ArgumentException("Start date cannot precede the scheduled date.");

        StartedDate = startedDate;
        Status = MaintenanceStatus.InProgress;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Complete(
        DateOnly completedDate,
        decimal actualCost,
        string? completionNotes,
        Guid completedByUserId)
    {
        if (Status != MaintenanceStatus.InProgress)
            throw new InvalidOperationException("Only work orders in progress can be completed.");

        if (completedDate == default ||
            (StartedDate.HasValue && completedDate < StartedDate.Value))
            throw new ArgumentException("Completion date cannot precede the start date.");

        if (actualCost < 0)
            throw new ArgumentOutOfRangeException(nameof(actualCost));

        if (completionNotes?.Length > 2000)
            throw new ArgumentException("Completion notes cannot exceed 2000 characters.");

        if (completedByUserId == Guid.Empty)
            throw new ArgumentException("Completing user is required.");

        CompletedDate = completedDate;
        ActualCost = decimal.Round(actualCost, 2);
        CompletionNotes = completionNotes?.Trim();
        CompletedByUserId = completedByUserId;
        Status = MaintenanceStatus.Completed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == MaintenanceStatus.Completed ||
            Status == MaintenanceStatus.Cancelled)
            throw new InvalidOperationException("This work order cannot be cancelled.");

        Status = MaintenanceStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkOverdue(DateOnly currentDate)
    {
        if (Status != MaintenanceStatus.Scheduled ||
            ScheduledDate >= currentDate)
            return;

        Status = MaintenanceStatus.Overdue;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string title,
        string description,
        MaintenancePriority priority,
        Guid? vendorId,
        string? vendorName,
        string? vendorContact,
        DateOnly scheduledDate,
        decimal estimatedCost)
    {
        if (Status != MaintenanceStatus.Scheduled &&
            Status != MaintenanceStatus.Overdue)
            throw new InvalidOperationException("Only scheduled or overdue work orders can be updated.");

        if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
            throw new ArgumentException("Title is required and cannot exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(description) || description.Length > 2000)
            throw new ArgumentException("Description is required and cannot exceed 2000 characters.");

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        if (vendorName?.Length > 200 || vendorContact?.Length > 200)
            throw new ArgumentException("Vendor details cannot exceed 200 characters.");

        if (scheduledDate == default)
            throw new ArgumentException("Scheduled date is required.");

        if (estimatedCost < 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedCost));

        Title = title.Trim();
        Description = description.Trim();
        Priority = priority;
        VendorId = vendorId == Guid.Empty ? null : vendorId;
        VendorName = vendorName?.Trim();
        VendorContact = vendorContact?.Trim();
        ScheduledDate = scheduledDate;
        EstimatedCost = decimal.Round(estimatedCost, 2);

        if (Status == MaintenanceStatus.Overdue)
            Status = MaintenanceStatus.Scheduled;

        UpdatedAtUtc = DateTime.UtcNow;
    }
}

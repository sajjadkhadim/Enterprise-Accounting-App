
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceSchedule : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public string ScheduleName { get; private set; } = string.Empty;
    public MaintenanceType MaintenanceType { get; private set; }
    public MaintenancePriority Priority { get; private set; }

    public string Description { get; private set; } = string.Empty;
    public int IntervalInDays { get; private set; }

    public DateOnly StartDate { get; private set; }
    public DateOnly? NextDueDate { get; private set; }
    public DateOnly? LastCompletedDate { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private FixedAssetMaintenanceSchedule() { }

    public FixedAssetMaintenanceSchedule(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        string scheduleName,
        MaintenanceType maintenanceType,
        MaintenancePriority priority,
        string description,
        int intervalInDays,
        DateOnly startDate) : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset is required.");

        if (string.IsNullOrWhiteSpace(scheduleName) || scheduleName.Length > 200)
            throw new ArgumentException("Schedule name is required and cannot exceed 200 characters.");

        if (!Enum.IsDefined(maintenanceType))
            throw new ArgumentOutOfRangeException(nameof(maintenanceType));

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        if (string.IsNullOrWhiteSpace(description) || description.Length > 2000)
            throw new ArgumentException("Description is required and cannot exceed 2000 characters.");

        if (intervalInDays < 1)
            throw new ArgumentOutOfRangeException(nameof(intervalInDays));

        if (startDate == default)
            throw new ArgumentException("Start date is required.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        ScheduleName = scheduleName.Trim();
        MaintenanceType = maintenanceType;
        Priority = priority;
        Description = description.Trim();
        IntervalInDays = intervalInDays;
        StartDate = startDate;
        NextDueDate = startDate;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Complete(DateOnly completionDate)
    {
        if (!IsActive)
            throw new InvalidOperationException("Inactive schedules cannot be completed.");

        if (completionDate == default)
            throw new ArgumentException("Completion date is required.");

        if (NextDueDate.HasValue && completionDate < NextDueDate.Value)
            throw new InvalidOperationException("Completion date cannot precede the scheduled due date.");

        if (LastCompletedDate.HasValue &&
            LastCompletedDate.Value >= NextDueDate)
        {
            throw new InvalidOperationException(
                "This maintenance schedule has already been completed for the current cycle.");
        }
        LastCompletedDate = completionDate;
        NextDueDate = completionDate.AddDays(IntervalInDays);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string scheduleName,
        MaintenanceType maintenanceType,
        MaintenancePriority priority,
        string description,
        int intervalInDays)
    {
        if (string.IsNullOrWhiteSpace(scheduleName) || scheduleName.Length > 200)
            throw new ArgumentException("Schedule name is required and cannot exceed 200 characters.");

        if (!Enum.IsDefined(maintenanceType))
            throw new ArgumentOutOfRangeException(nameof(maintenanceType));

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        if (string.IsNullOrWhiteSpace(description) || description.Length > 2000)
            throw new ArgumentException("Description is required and cannot exceed 2000 characters.");

        if (intervalInDays < 1)
            throw new ArgumentOutOfRangeException(nameof(intervalInDays));

        ScheduleName = scheduleName.Trim();
        MaintenanceType = maintenanceType;
        Priority = priority;
        Description = description.Trim();
        IntervalInDays = intervalInDays;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}


namespace Accounting.FixedAssets.Domain.Transfers.Entities;

public sealed class FixedAssetIntercompanySettings
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid DueFromAccountId { get; private set; }
    public Guid DueToAccountId { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private FixedAssetIntercompanySettings()
    {
    }

    public FixedAssetIntercompanySettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid dueFromAccountId,
        Guid dueToAccountId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (dueFromAccountId == Guid.Empty ||
            dueToAccountId == Guid.Empty)
            throw new ArgumentException("Intercompany accounts are required.");

        if (dueFromAccountId == dueToAccountId)
            throw new ArgumentException(
                "Due-from and due-to accounts must be different.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        DueFromAccountId = dueFromAccountId;
        DueToAccountId = dueToAccountId;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAccounts(
        Guid dueFromAccountId,
        Guid dueToAccountId)
    {
        if (dueFromAccountId == Guid.Empty ||
            dueToAccountId == Guid.Empty)
            throw new ArgumentException("Intercompany accounts are required.");

        if (dueFromAccountId == dueToAccountId)
            throw new ArgumentException(
                "Due-from and due-to accounts must be different.");

        DueFromAccountId = dueFromAccountId;
        DueToAccountId = dueToAccountId;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}

namespace Accounting.Infrastructure.Tenancy;

public interface IBackgroundTenantContextAccessor
{
    void SetTenant(Guid tenantId);
}
using Accounting.Domain.Common.Interfaces;

namespace Accounting.Infrastructure.Tenancy;

public sealed class BackgroundTenantContextAccessor
    : IBackgroundTenantContextAccessor
{
    private readonly TenantContext _tenantContext;

    public BackgroundTenantContextAccessor(TenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    public void SetTenant(Guid tenantId)
    {
        _tenantContext.SetTenant(tenantId);
    }
}
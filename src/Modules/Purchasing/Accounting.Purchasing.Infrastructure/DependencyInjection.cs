
using Accounting.Infrastructure.Persistence.Configurations;
using Accounting.Purchasing.Domain.Approvals.Interfaces;
using Accounting.Purchasing.Domain.Requisitions.Interfaces;
using Accounting.Purchasing.Infrastructure.Approvals.Repositories;
using Accounting.Purchasing.Infrastructure.Configurations;
using Accounting.Purchasing.Infrastructure.Requisitions.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Purchasing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPurchasingInfrastructure(
        this IServiceCollection services)
    {

        services.AddScoped<IAppDbContextModelConfiguration, PurchasingModelConfiguration>();

        services.AddScoped<IPurchaseRequisitionRepository, PurchaseRequisitionRepository>();
        services.AddScoped<IApprovalWorkflowRepository, ApprovalWorkflowRepository>();
        services.AddScoped<IApprovalPolicyRepository, ApprovalPolicyRepository>();

        return services;
    }
}

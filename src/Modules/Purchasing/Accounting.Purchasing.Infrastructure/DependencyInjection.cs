
using Accounting.Infrastructure.Persistence.Configurations;
using Accounting.Purchasing.Domain.Approvals.Interfaces;
using Accounting.Purchasing.Domain.Invoices.Interfaces;
using Accounting.Purchasing.Domain.PurchaseOrders.Interfaces;
using Accounting.Purchasing.Domain.Quotations.Interfaces;
using Accounting.Purchasing.Domain.Requisitions.Interfaces;
using Accounting.Purchasing.Domain.Rfqs.Interfaces;
using Accounting.Purchasing.Infrastructure.Approvals.Repositories;
using Accounting.Purchasing.Infrastructure.Configurations;
using Accounting.Purchasing.Infrastructure.Invoices.Repositories;
using Accounting.Purchasing.Infrastructure.PurchaseOrders.Repositories;
using Accounting.Purchasing.Infrastructure.Quotations.Repositories;
using Accounting.Purchasing.Infrastructure.Requisitions.Repositories;
using Accounting.Purchasing.Infrastructure.Rfqs.Repositories;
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
        services.AddScoped<IRequestForQuotationRepository, RequestForQuotationRepository>();
        services.AddScoped<IRfqSupplierInvitationRepository, RfqSupplierInvitationRepository>();
        services.AddScoped<ISupplierQuotationRepository, SupplierQuotationRepository>();
        services.AddScoped<ISupplierQuotationComparisonRepository, SupplierQuotationComparisonRepository>();
        services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
        services.AddScoped<ISupplierInvoiceRepository, SupplierInvoiceRepository>();
        services.AddScoped<ISupplierInvoiceMatchingAuditRepository, SupplierInvoiceMatchingAuditRepository>();

        return services;
    }
}

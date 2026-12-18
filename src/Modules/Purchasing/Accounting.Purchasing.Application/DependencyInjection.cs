
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Accounting.Purchasing.Application.Approvals.Services;
using Accounting.Purchasing.Application.Requisitions.Interfaces;
using Accounting.Purchasing.Application.Requisitions.Services;
using Accounting.Purchasing.Application.Rfqs.Interfaces;
using Accounting.Purchasing.Application.Rfqs.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Purchasing.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPurchasingApplication(
        this IServiceCollection services)
    {
        // Requisition
        services.AddScoped<IPurchaseRequisitionService, PurchaseRequisitionService>();

        // Approval
        services.AddScoped<IApprovalWorkflowService, ApprovalWorkflowService>();
        services.AddScoped<IApprovalPolicyService, ApprovalPolicyService>();

        // RFQ
        services.AddScoped<IRequestForQuotationService, RequestForQuotationService>();
        services.AddScoped<IRfqSupplierInvitationService, RfqSupplierInvitationService>();


        return services;
    }
}

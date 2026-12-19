
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Accounting.Purchasing.Application.Approvals.Services;
using Accounting.Purchasing.Application.Invoices.Interfaces;
using Accounting.Purchasing.Application.Invoices.Services;
using Accounting.Purchasing.Application.PurchaseOrders.Interfaces;
using Accounting.Purchasing.Application.PurchaseOrders.Services;
using Accounting.Purchasing.Application.Quotations.Interfaces;
using Accounting.Purchasing.Application.Quotations.Services;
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

        // Quotation
        services.AddScoped<ISupplierQuotationService, SupplierQuotationService>();
        services.AddScoped<ISupplierQuotationComparisonService, SupplierQuotationComparisonService>();

        // Purchase Order
        services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();

        // Invoices
        services.AddScoped<ISupplierInvoiceService, SupplierInvoiceService>();
        services.AddScoped<ISupplierInvoiceMatchingService, SupplierInvoiceMatchingService>();
        services.AddScoped<IPostSupplierInvoiceService, PostSupplierInvoiceService>();

        return services;
    }
}

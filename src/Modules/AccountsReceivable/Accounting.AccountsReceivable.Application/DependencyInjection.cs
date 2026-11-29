
using Accounting.AccountsReceivable.Application.CreditNotes.Services;
using Accounting.AccountsReceivable.Application.Customers.Services;
using Accounting.AccountsReceivable.Application.Invoices.Services;
using Accounting.AccountsReceivable.Application.Receipts.Services;
using Accounting.AccountsReceivable.Application.Reports.Services;
using Accounting.AccountsReceivable.Application.Settings.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.AccountsReceivable.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAccountsReceivableApplication(
        this IServiceCollection services)
    {

        services.AddScoped<CreateCustomerService>();
        services.AddScoped<CustomerInquiryService>();

        services.AddScoped<CreateCustomerInvoiceService>();
        services.AddScoped<CustomerInvoiceInquiryService>();
        services.AddScoped<SubmitCustomerInvoiceForApprovalService>();
        services.AddScoped<RejectCustomerInvoiceService>();
        services.AddScoped<VoidCustomerInvoiceService>();
        services.AddScoped<ApproveCustomerInvoiceService>();
        services.AddScoped<PostCustomerInvoiceService>();

        services.AddScoped<CreateCustomerReceiptService>();
        services.AddScoped<CustomerReceiptInquiryService>();
        services.AddScoped<PostCustomerReceiptService>();
        services.AddScoped<ReverseCustomerReceiptService>();
        services.AddScoped<VoidCustomerReceiptService>();

        services.AddScoped<CreateCustomerCreditNoteService>();
        services.AddScoped<CustomerCreditNoteInquiryService>();
        services.AddScoped<SubmitCustomerCreditNoteForApprovalService>();
        services.AddScoped<ApproveCustomerCreditNoteService>();
        services.AddScoped<RejectCustomerCreditNoteService>();
        services.AddScoped<VoidCustomerCreditNoteService>();
        services.AddScoped<PostCustomerCreditNoteService>();
        services.AddScoped<ApplyCustomerCreditNoteService>();

        services.AddScoped<CustomerAgingReportService>();
        services.AddScoped<CustomerStatementService>();

        services.AddScoped<ConfigureAccountsReceivableSettingsService>();
        services.AddScoped<AccountsReceivableSettingsInquiryService>();

        return services;
    }
}

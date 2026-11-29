
using Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsReceivable.Domain.Customers.Interfaces;
using Accounting.AccountsReceivable.Domain.Invoices.Interfaces;
using Accounting.AccountsReceivable.Domain.Receipts.Interfaces;
using Accounting.AccountsReceivable.Domain.Reports.Interfaces;
using Accounting.AccountsReceivable.Domain.Settings.Interfaces;
using Accounting.AccountsReceivable.Infrastructure.Configurations;
using Accounting.AccountsReceivable.Infrastructure.CreditNotes.Repositories;
using Accounting.AccountsReceivable.Infrastructure.Customers.Repositories;
using Accounting.AccountsReceivable.Infrastructure.Invoices.Repositories;
using Accounting.AccountsReceivable.Infrastructure.Receipts.Repositories;
using Accounting.AccountsReceivable.Infrastructure.Reports.Repositories;
using Accounting.AccountsReceivable.Infrastructure.Settings.Repositories;
using Accounting.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.AccountsReceivable.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAccountsReceivableInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<IAppDbContextModelConfiguration, AccountsReceivableModelConfiguration>();

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerInvoiceRepository, CustomerInvoiceRepository>();
        services.AddScoped<ICustomerReceiptRepository, CustomerReceiptRepository>();
        services.AddScoped<ICustomerCreditNoteRepository, CustomerCreditNoteRepository>();
        services.AddScoped<ICustomerCreditNoteApplicationRepository, CustomerCreditNoteApplicationRepository>();

        services.AddScoped<IAccountsReceivableReportRepository, AccountsReceivableReportRepository>();
        
        services.AddScoped<IAccountsReceivableSettingsRepository, AccountsReceivableSettingsRepository>();

        return services;
    }
}

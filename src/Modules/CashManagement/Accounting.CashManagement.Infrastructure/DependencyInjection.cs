using Accounting.CashManagement.Application.Reconciliation.Interfaces;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.CashManagement.Domain.Reconciliation.Interfaces;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.CashManagement.Infrastructure.BankAccounts.Repositories;
using Accounting.CashManagement.Infrastructure.Configurations;
using Accounting.CashManagement.Infrastructure.Forecasting.Repositories;
using Accounting.CashManagement.Infrastructure.Reconciliation.Repositories;
using Accounting.CashManagement.Infrastructure.Statements.Repositories;
using Accounting.CashManagement.Infrastructure.Transactions.Repositories;
using Accounting.CashManagement.Infrastructure.Transfers.Repositories;
using Accounting.Infrastructure.Persistence.Configurations;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.CashManagement.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddCashManagementInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<IAppDbContextModelConfiguration, CashManagementModelConfiguration>();

        services.AddScoped<IBankAccountRepository, BankAccountRepository>();
        services.AddScoped<ICashTransactionRepository, CashTransactionRepository>();
        services.AddScoped<IBankTransferRepository, BankTransferRepository>();
        services.AddScoped<IBankStatementRepository, BankStatementRepository>();
        services.AddScoped<IBankReconciliationAuditLogRepository, BankReconciliationAuditLogRepository>();
        services.AddScoped<ICashForecastDataProvider, CashForecastDataProvider>();
        services.AddScoped<IForecastAdjustmentRepository, ForecastAdjustmentRepository>();
        services.AddScoped<IForecastAdjustmentAuditLogRepository, ForecastAdjustmentAuditLogRepository>();
        services.AddScoped<IBankAccountStatusAuditLogRepository, BankAccountStatusAuditLogRepository>();
        services.AddScoped<IBankStatementExceptionHistoryRepository, BankStatementExceptionHistoryRepository>();
        services.AddScoped<IBankStatementReviewRepository, BankStatementReviewRepository>();
        services.AddScoped<IBankStatementExceptionAgingSettingsRepository, BankStatementExceptionAgingSettingsRepository>();
        services.AddScoped<IAutomatedBankReconciliationAuditLogRepository, AutomatedBankReconciliationAuditLogRepository>();

        
        return services;
    }
}
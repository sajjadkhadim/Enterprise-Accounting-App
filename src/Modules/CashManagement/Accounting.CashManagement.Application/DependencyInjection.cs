using Accounting.CashManagement.Application.BankAccounts.Services;
using Accounting.CashManagement.Application.Reconciliation.Services;
using Accounting.CashManagement.Application.Statements.Services;
using Accounting.CashManagement.Application.Transactions.Services;
using Accounting.CashManagement.Application.Transfers.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.CashManagement.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddCashManagementApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateBankAccountService>();
        services.AddScoped<BankAccountInquiryService>();
        services.AddScoped<UpdateBankAccountService>();
        services.AddScoped<ChangeBankAccountStatusService>();
        services.AddScoped<BankAccountListService>();

        services.AddScoped<CreateCashTransactionService>();
        services.AddScoped<CashTransactionInquiryService>();
        services.AddScoped<CashTransactionListService>();
        services.AddScoped<SubmitCashTransactionForApprovalService>();
        services.AddScoped<ApproveCashTransactionService>();
        services.AddScoped<PostCashTransactionService>();

        services.AddScoped<CreateBankTransferService>();
        services.AddScoped<BankTransferInquiryService>();
        services.AddScoped<BankTransferListService>();
        services.AddScoped<SubmitBankTransferForApprovalService>();
        services.AddScoped<ApproveBankTransferService>();
        services.AddScoped<PostBankTransferService>();
        // Bank Statement
        services.AddScoped<CreateBankStatementService>();
        services.AddScoped<BankStatementInquiryService>();
        services.AddScoped<BankStatementListService>();
        services.AddScoped<AddBankStatementLineService>();
        services.AddScoped<MatchBankStatementLineService>();
        services.AddScoped<ImportBankStatementService>();
        // Reconciliation
        services.AddScoped<ReconcileBankStatementService>();
        services.AddScoped<BankReconciliationAuditHistoryService>();
        services.AddScoped<BankReconciliationReportService>();
        services.AddScoped<BankReconciliationDashboardService>();
        // Cash Flow
        services.AddScoped<CashFlowReportService>();
        services.AddScoped<MonthlyCashFlowReportService>();
        services.AddScoped<CashFlowComparisonReportService>();
        services.AddScoped<CashPositionReportService>();
        services.AddScoped<CashForecastReportService>();
        
        return services;
    }
}
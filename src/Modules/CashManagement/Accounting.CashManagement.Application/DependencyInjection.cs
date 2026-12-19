using Accounting.CashManagement.Application.BankAccounts.Services;
using Accounting.CashManagement.Application.Forecasting.Services;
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
        // Bank Account
        services.AddScoped<CreateBankAccountService>();
        services.AddScoped<BankAccountInquiryService>();
        services.AddScoped<UpdateBankAccountService>();
        services.AddScoped<ChangeBankAccountStatusService>();
        services.AddScoped<BankAccountStatusAuditHistoryService>();
        services.AddScoped<BankAccountListService>();
        services.AddScoped<BankAccountBalanceInquiryService>();
        services.AddScoped<BankAccountTransactionHistoryService>();
        services.AddScoped<BankAccountStatementSummaryService>();
        services.AddScoped<BankAccountReconciliationOverviewService>();

        // Cash Transaction
        services.AddScoped<CreateCashTransactionService>();
        services.AddScoped<CashTransactionInquiryService>();
        services.AddScoped<CashTransactionListService>();
        services.AddScoped<SubmitCashTransactionForApprovalService>();
        services.AddScoped<ApproveCashTransactionService>();
        services.AddScoped<PostCashTransactionService>();
        services.AddScoped<VoidCashTransactionService>();

        // Bank Transfer
        services.AddScoped<CreateBankTransferService>();
        services.AddScoped<BankTransferInquiryService>();
        services.AddScoped<BankTransferListService>();
        services.AddScoped<SubmitBankTransferForApprovalService>();
        services.AddScoped<ApproveBankTransferService>();
        services.AddScoped<PostBankTransferService>();
        services.AddScoped<VoidBankTransferService>();

        // Bank Statement
        services.AddScoped<CreateBankStatementService>();
        services.AddScoped<BankStatementInquiryService>();
        services.AddScoped<BankStatementListService>();
        services.AddScoped<AddBankStatementLineService>();
        services.AddScoped<MatchBankStatementLineService>();
        services.AddScoped<ImportBankStatementService>();
        services.AddScoped<CancelBankStatementService>();
        services.AddScoped<IgnoreBankStatementLineService>();
        services.AddScoped<BankStatementExceptionInquiryService>();
        services.AddScoped<ReinstateBankStatementLineService>();
        services.AddScoped<BankStatementExceptionHistoryService>();
        services.AddScoped<BankStatementExceptionDashboardService>();
        services.AddScoped<BankStatementExceptionAgingSettingsService>();
        services.AddScoped<AutomatedBankReconciliationService>();
        services.AddScoped<ConfirmAutomatedBankReconciliationService>();
        services.AddScoped<AutomatedBankReconciliationAuditHistoryService>();
        services.AddScoped<RejectAutomatedBankReconciliationService>();

        // Reconciliation
        services.AddScoped<ReconcileBankStatementService>();
        services.AddScoped<AssignBankStatementReviewerService>();
        services.AddScoped<SubmitBankStatementForApprovalService>();
        services.AddScoped<ApproveBankStatementReviewService>();
        services.AddScoped<RejectBankStatementReviewService>();
        services.AddScoped<BankStatementReviewInquiryService>();
        services.AddScoped<BankReconciliationAuditHistoryService>();
        services.AddScoped<BankReconciliationReportService>();
        services.AddScoped<BankReconciliationDashboardService>();
        services.AddScoped<BankAccountReconciliationSummaryService>();
        services.AddScoped<BankReconciliationPeriodComparisonService>();
        services.AddScoped<BankReconciliationMonthlyTrendService>();
        services.AddScoped<BankAccountMonthlyReconciliationTrendService>();
        services.AddScoped<BankReconciliationPerformanceDashboardService>();
        services.AddScoped<ExportBankReconciliationReportPdfService>();
        services.AddScoped<BankStatementExceptionAnalyticsService>();

        // Cash Flow
        services.AddScoped<CashFlowReportService>();
        services.AddScoped<MonthlyCashFlowReportService>();
        services.AddScoped<CashFlowComparisonReportService>();
        services.AddScoped<CashPositionReportService>();
        services.AddScoped<CashForecastReportService>();
        
        // Forecasting
        services.AddScoped<CreateForecastAdjustmentService>();
        services.AddScoped<SubmitForecastAdjustmentService>();
        services.AddScoped<ApproveForecastAdjustmentService>();
        services.AddScoped<RejectForecastAdjustmentService>();
        services.AddScoped<CancelForecastAdjustmentService>();
        services.AddScoped<ForecastAdjustmentInquiryService>();
        services.AddScoped<ForecastAdjustmentListService>();
        services.AddScoped<UpdateForecastAdjustmentService>();
        services.AddScoped<ForecastAdjustmentAuditHistoryService>();

        return services;
    }
}
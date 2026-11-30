using Accounting.CashManagement.Application.BankAccounts.Services;
using Accounting.CashManagement.Application.Transactions.Services;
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
        
        return services;
    }
}